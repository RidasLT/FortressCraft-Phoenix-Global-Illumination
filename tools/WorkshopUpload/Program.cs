using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;
using Steamworks;

// First upload of the Public Edition through the logged-in Steam client. No credentials are used.
//   WorkshopUpload list                               prints the owner's items of this game, changes nothing
//   WorkshopUpload publish <mod folder> <gallery>     creates a NEW PRIVATE item, or goes on with the one in WorkshopFileId.config
// It never makes an item public and stops if the item is any other mod of the owner.
static class Program
{
    const string Id = "InferSSD.PhoenixGlobalIllumination", Title = "Phoenix Global Illumination";
    static readonly AppId_t App = new AppId_t(1038080);
    class Stop : Exception { public Stop(string m) : base(m) { } }
    static void Need(bool ok, string why) { if (!ok) throw new Stop(why); }

    static T Wait<T>(SteamAPICall_t call, int seconds, string what)
    {
        T value = default; bool done = false, io = false;
        using var cr = CallResult<T>.Create((r, f) => { value = r; io = f; done = true; });
        cr.Set(call);
        for (var end = DateTime.UtcNow.AddSeconds(seconds); !done && DateTime.UtcNow < end; Thread.Sleep(100)) SteamAPI.RunCallbacks();
        Need(done, what + ": no answer from Steam, run list before anything else"); Need(!io, what + ": connection failure");
        return value;
    }

    static List<SteamUGCDetails_t> Mine()
    {
        var all = new List<SteamUGCDetails_t>();
        for (uint page = 1; ; page++)
        {
            var q = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Published,
                EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items, EUserUGCListSortOrder.k_EUserUGCListSortOrder_CreationOrderDesc, App, App, page);
            SteamUGC.SetAllowCachedResponse(q, 0);
            var r = Wait<SteamUGCQueryCompleted_t>(SteamUGC.SendQueryUGCRequest(q), 60, "list of items");
            Need(r.m_eResult == EResult.k_EResultOK, "list of items: " + r.m_eResult);
            for (uint i = 0; i < r.m_unNumResultsReturned; i++) { SteamUGC.GetQueryUGCResult(r.m_handle, i, out var d); all.Add(d); }
            SteamUGC.ReleaseQueryUGCRequest(q);
            if (r.m_unNumResultsReturned == 0 || all.Count >= r.m_unTotalMatchingResults) return all;
        }
    }

    static SteamUGCDetails_t Get(PublishedFileId_t item, out List<string> gallery)
    {
        var q = SteamUGC.CreateQueryUGCDetailsRequest(new[] { item }, 1);
        SteamUGC.SetReturnLongDescription(q, true); SteamUGC.SetReturnAdditionalPreviews(q, true); SteamUGC.SetAllowCachedResponse(q, 0);
        var r = Wait<SteamUGCQueryCompleted_t>(SteamUGC.SendQueryUGCRequest(q), 60, "item");
        Need(r.m_eResult == EResult.k_EResultOK && r.m_unNumResultsReturned == 1, "item: " + r.m_eResult);
        SteamUGC.GetQueryUGCResult(q, 0, out var d); gallery = new List<string>();
        Need(d.m_eResult == EResult.k_EResultOK, "item: " + d.m_eResult);
        for (uint i = 0; i < SteamUGC.GetQueryUGCNumAdditionalPreviews(q, 0); i++)
        { SteamUGC.GetQueryUGCAdditionalPreview(q, 0, i, out _, 1024, out string name, 260, out _); gallery.Add(name); }
        SteamUGC.ReleaseQueryUGCRequest(q); return d;
    }

    static void Submit(UGCUpdateHandle_t h, string note, string what)
    {
        var r = Wait<SubmitItemUpdateResult_t>(SteamUGC.SubmitItemUpdate(h, note), 600, what);
        Console.WriteLine($"{what}: {r.m_eResult} needsAgreement={r.m_bUserNeedsToAcceptWorkshopLegalAgreement}");
        Need(r.m_eResult == EResult.k_EResultOK, what + " failed");
    }

    static int Main(string[] a)
    {
        bool publish = a.Length == 3 && a[0] == "publish";
        if (!publish && !(a.Length == 1 && a[0] == "list")) { Console.WriteLine("usage: list | publish <mod folder> <gallery>"); return 1; }
        if (!SteamAPI.Init()) { Console.WriteLine("SteamAPI.Init failed"); return 2; }
        try
        {
            Need(SteamUtils.GetAppID() == App && SteamUser.BLoggedOn(), "wrong app or not logged on");
            var mine = Mine();
            foreach (var d in mine) Console.WriteLine($"item {d.m_nPublishedFileId} '{d.m_rgchTitle}' {d.m_eVisibility} updated={DateTimeOffset.FromUnixTimeSeconds(d.m_rtimeUpdated):u} bytes={d.m_nFileSize}");
            if (!publish) return 0;

            string mod = Path.GetFullPath(a[1]), content = Path.Combine(mod, "1"), cover = Path.Combine(mod, "SteamPreview.png"), idFile = Path.Combine(mod, "WorkshopFileId.config");
            var x = new XmlDocument(); x.Load(Path.Combine(content, "mod.config")); string V(string n) => x.SelectSingleNode("/ModConfiguration/" + n).InnerText;
            Need(Path.GetFileName(mod) == Id && V("Id") == Id && V("Name") == Title && V("Visability") == "Private", "not the prepared mod");
            var files = Directory.GetFiles(content, "*", SearchOption.AllDirectories);
            Need(files.Length == 3 && File.Exists(cover), "folder 1 must hold three files, the cover beside it");
            var pictures = Directory.GetFiles(Path.GetFullPath(a[2]), "0[2-7]*.jpg".Replace("[2-7]", "?")).Where(p => Path.GetFileName(p)[1] is >= '2' and <= '7').OrderBy(p => p, StringComparer.Ordinal).ToArray();
            Need(pictures.Length == 6, "six gallery pictures expected");

            PublishedFileId_t item;
            if (File.Exists(idFile))
            {
                item = new PublishedFileId_t(ulong.Parse(File.ReadAllText(idFile).Trim()));
                var known = mine.Where(d => d.m_nPublishedFileId == item).ToArray();
                Need(known.Length == 1 && (known[0].m_rgchTitle == Title || known[0].m_rgchTitle == ""), "WorkshopFileId.config is of another item");
            }
            else
            {
                Need(!mine.Any(d => d.m_rgchTitle == Title || d.m_rgchTitle == ""), "an item of this name or without a name exists already");
                var c = Wait<CreateItemResult_t>(SteamUGC.CreateItem(App, EWorkshopFileType.k_EWorkshopFileTypeFirst), 120, "create");
                Need(c.m_eResult == EResult.k_EResultOK, "create: " + c.m_eResult);
                item = c.m_nPublishedFileId; Need(!mine.Any(d => d.m_nPublishedFileId == item), "Steam returned an existing item");
                File.WriteAllText(idFile, item.m_PublishedFileId.ToString());
                Console.WriteLine($"created {item} needsAgreement={c.m_bUserNeedsToAcceptWorkshopLegalAgreement}");
            }
            var now = Get(item, out var gallery);
            Need(now.m_ulSteamIDOwner == SteamUser.GetSteamID().m_SteamID && now.m_eVisibility != ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic || now.m_rgchTitle == "", "item is public or not the owner's");

            string text = V("Description").Replace("\r\n", "\n");
            var h = SteamUGC.StartItemUpdate(App, item);
            Need(SteamUGC.SetItemVisibility(h, ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate) && SteamUGC.SetItemTitle(h, Title)
                && SteamUGC.SetItemDescription(h, text) && SteamUGC.SetItemTags(h, V("Tags").Split(',')) && SteamUGC.SetItemContent(h, content) && SteamUGC.SetItemPreview(h, cover), "a value was refused");
            Submit(h, V("ChangeNode"), "mod, text, cover");
            // One by one, so that Steam keeps the order.
            foreach (var p in pictures.Where(p => !gallery.Contains(Path.GetFileName(p))))
            {
                h = SteamUGC.StartItemUpdate(App, item);
                Need(SteamUGC.AddItemPreviewFile(h, p, EItemPreviewType.k_EItemPreviewType_Image), "picture refused");
                Submit(h, null, Path.GetFileName(p));
            }
            Thread.Sleep(4000); now = Get(item, out gallery);
            long size = files.Sum(f => new FileInfo(f).Length); bool all = true;
            void Check(bool ok, string w) { all &= ok; Console.WriteLine((ok ? "PASS " : "FAIL ") + w); }
            Check(now.m_rgchTitle == Title, "title " + now.m_rgchTitle);
            Check(now.m_eVisibility == ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate, "visibility " + now.m_eVisibility);
            Check(now.m_rgchDescription.Replace("\r\n", "\n") == text, $"description {now.m_rgchDescription.Length} of {text.Length} characters, identical");
            Check(now.m_nFileSize == size, $"content {now.m_nFileSize} of {size} bytes");
            Check(now.m_nPreviewFileSize == new FileInfo(cover).Length, $"cover {now.m_nPreviewFileSize} bytes");
            Check(string.Join(",", now.m_rgchTags.Split(',').OrderBy(t => t)) == "Graphics,Lighting", "tags " + now.m_rgchTags);
            Check(gallery.SequenceEqual(pictures.Select(Path.GetFileName)), "gallery " + string.Join(", ", gallery));
            var later = Mine();
            Check(mine.Where(d => d.m_nPublishedFileId != item).All(d => later.Any(e => e.m_nPublishedFileId == d.m_nPublishedFileId && e.m_rtimeUpdated == d.m_rtimeUpdated && e.m_nFileSize == d.m_nFileSize && e.m_eVisibility == d.m_eVisibility)), "other items unchanged");
            Console.WriteLine("https://steamcommunity.com/sharedfiles/filedetails/?id=" + item);
            return all ? 0 : 5;
        }
        catch (Stop e) { Console.WriteLine("STOPPED: " + e.Message); return 4; }
        finally { SteamAPI.Shutdown(); }
    }
}
