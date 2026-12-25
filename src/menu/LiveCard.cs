using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace PhoenixGlobalIllumination
{
    // 0.1.4 the Live Message card: the current message, its answers and their keys. 0.1.5: it stands at the bottom centre,
    // directly above the game's hotbar, and grows upwards; below it a small strip says what Live Tuning is doing. Both exist
    // only during a session, take no input by themselves and are drawn again only when something on them changes.
    internal sealed class LiveCard : IDisposable
    {
        internal const string Title = "LIVE MESSAGE", Needed = "YOUR ANSWER IS NEEDED";
        internal static readonly string[] Kinds = { "INFORMATION", "PLEASE DO THIS", "SUCCESS", "IMPORTANT" };
        internal static readonly Color[] Colors = { new Color(.35f, .64f, 1), new Color(1, .80f, .22f), new Color(.36f, .82f, .46f), new Color(1, .33f, .29f) };
        // The fixed texts beside a message, in the language that the agent writes in ("lang=" of its command).
        internal sealed class Words { internal string Unlock, Close, Skip, Mouse, Sent, Arrived; }
        internal static readonly Words English = new Words { Unlock = "Unlock camera", Close = "Close", Skip = "Close without an answer",
            Mouse = "Open the menu with NUM * and click an answer.", Sent = "Answer sent: ", Arrived = "Answer received: " };
        internal static readonly Words Lithuanian = new Words { Unlock = "Atrakinti kamerą", Close = "Uždaryti", Skip = "Uždaryti be atsakymo",
            Mouse = "Atidaryk meniu su NUM * ir spustelėk atsakymą.", Sent = "Atsakymas išsiųstas: ", Arrived = "Atsakymas gautas: " };
        internal static string Key(string key, string text) => "NUM " + key + " — " + text;
        static Color Of(LiveSession.Phase p) => p == LiveSession.Phase.Still ? Surface.Orange : p == LiveSession.Phase.Paused ? Surface.Muted :
            Colors[(int)(p == LiveSession.Phase.Waiting ? LiveNotes.Kind.Action : p == LiveSession.Phase.Running ? LiveNotes.Kind.Info : LiveNotes.Kind.Success)];
        PanelSettings panel;
        GameObject host;
        UIDocument document;
        VisualElement root, stack, window, stripe, buttons, strip, dot;
        Label sender, kind, text, reply, hint, state, locked, release;
        readonly Label[] options = new Label[LiveNotes.MaxOptions];
        int width, height;
        bool shown, hidden;
        internal bool Alive => host && document && document.isActiveAndEnabled && document.rootVisualElement == root && root?.panel != null;
        // On screen in the frame that is being made.
        internal bool Shown => shown && !hidden;

        internal bool Open()
        {
            document = Surface.Host("Phoenix Global Illumination • Live Message", out panel, out host);
            root = document ? document.rootVisualElement : null;
            if (root == null) { Dispose(); return false; }
            root.StretchToParentSize();
            root.pickingMode = PickingMode.Ignore;
            // Fixed at its lower edge: whatever is in it, it grows upwards.
            stack = Surface.Box(root, Layout.Card, 0, Color.clear);
            stack.style.position = Position.Absolute;
            stack.style.height = StyleKeyword.Auto;
            stack.style.alignItems = Align.Center;
            window = Surface.Box(stack, Layout.Card, 0, Surface.Ink, 8);
            window.style.height = StyleKeyword.Auto;
            window.style.overflow = Overflow.Hidden;
            window.style.paddingLeft = Layout.CardPad + Layout.CardStripe; window.style.paddingRight = Layout.CardPad;
            window.style.paddingTop = window.style.paddingBottom = Layout.CardPadY;
            window.style.marginBottom = Layout.CardGap;
            stripe = Surface.Box(window, Layout.CardStripe, 0, Surface.Orange);
            stripe.style.position = Position.Absolute; stripe.style.height = StyleKeyword.Auto;
            stripe.style.left = stripe.style.top = stripe.style.bottom = 0;
            var top = Surface.Strip(window, Layout.CardBody, 26);
            Surface.Text(top, Title, Layout.CardTitle, Layout.Title, Surface.Orange, true);
            Surface.Spacer(top);
            sender = Plain(Surface.Text(top, "", Layout.CardSender, Layout.Chip, Surface.Muted, true));
            sender.style.unityTextAlign = TextAnchor.MiddleRight;
            kind = Surface.Text(window, "", Layout.CardBody, Layout.Small, Surface.White, true);
            text = Plain(Surface.Text(window, "", Layout.CardBody, Layout.CardText, Surface.White));
            Wrap(text); text.style.marginTop = 2; text.style.marginBottom = 10;
            buttons = Surface.Box(window, Layout.CardBody, 0, Color.clear);
            buttons.style.height = StyleKeyword.Auto; buttons.style.flexDirection = FlexDirection.Row; buttons.style.flexWrap = UnityEngine.UIElements.Wrap.Wrap;
            for (int i = 0; i < options.Length; i++)
            {
                var o = options[i] = Plain(Surface.Chip(buttons, "", 0));
                o.style.width = StyleKeyword.Auto; o.style.height = Layout.CardAnswer; o.style.fontSize = Layout.CardOption;
                o.style.paddingLeft = o.style.paddingRight = Layout.CardChip; o.style.marginRight = Layout.CardGap; o.style.marginBottom = Layout.CardGap;
            }
            reply = Plain(Surface.Text(window, "", Layout.CardBody, Layout.CardOption, Surface.White, true));
            hint = Surface.Text(window, "", Layout.CardBody, Layout.Small, Surface.Muted);
            strip = Surface.Strip(stack, 0, Layout.CardStrip);
            strip.style.width = StyleKeyword.Auto; strip.style.paddingLeft = strip.style.paddingRight = Layout.CardChip;
            strip.style.borderTopLeftRadius = strip.style.borderTopRightRadius = strip.style.borderBottomLeftRadius = strip.style.borderBottomRightRadius = 6;
            dot = Surface.Box(strip, Layout.CardDot, Layout.CardDot, Surface.Orange, Layout.CardDot / 2);
            dot.style.marginRight = Layout.CardGap;
            state = Piece("", Surface.White, true, 0);
            locked = Piece(LiveSession.LockedText, Surface.Orange, false, Layout.CardChip);
            release = Piece("", Surface.White, true, Layout.CardChip);
            Surface.Show(stack, false);
            foreach (var v in root.Query<VisualElement>().ToList()) v.pickingMode = PickingMode.Ignore;
            Place();
            return true;
        }
        Label Piece(string s, Color color, bool bold, int left)
        {
            var v = Surface.Text(strip, s, 0, Layout.Small, color, bold);
            v.style.width = StyleKeyword.Auto; v.style.marginLeft = left; return v;
        }
        // A message is text and nothing else.
        static Label Plain(Label v) { v.enableRichText = false; v.parseEscapeSequences = false; return v; }
        static void Wrap(Label v) { v.style.height = StyleKeyword.Auto; v.style.whiteSpace = WhiteSpace.Normal; }
        internal void Place()
        {
            if (width == Screen.width && height == Screen.height) return;
            width = Screen.width; height = Screen.height;
            float zoom = panel.scale = Layout.CardZoom(width, height);
            stack.style.left = Layout.CardLeft(width, zoom);
            stack.style.bottom = Layout.CardBottom(width, height) / zoom;
        }
        // Out of the picture and back.
        internal void Hide(bool on) { hidden = on; if (stack != null) Surface.Show(stack, Shown); }
        // keys, close: the owner has not given these keys to the game, so they can answer and close.
        internal void Draw(LiveNotes n, LiveSession.Phase phase, bool isLocked, bool keys, bool close, Words words)
        {
            shown = true;
            Surface.Show(stack, Shown);
            dot.style.backgroundColor = Of(phase);
            state.text = LiveSession.Phases[(int)phase];
            Surface.Show(locked, isLocked); Surface.Show(release, isLocked);
            release.text = Key("0", words.Unlock);
            Surface.Show(window, n.Visible);
            if (!n.Visible) return;
            var color = Colors[(int)n.Type];
            stripe.style.backgroundColor = color;
            bool pending = n.Question && n.Status == LiveNotes.Reply.Pending, answered = n.Question && n.Status == LiveNotes.Reply.Answered;
            sender.text = n.Sender;
            kind.text = pending ? Needed : Kinds[(int)n.Type]; kind.style.color = color;
            text.text = n.Text;
            Surface.Show(buttons, pending);
            for (int i = 0; i < options.Length; i++)
            {
                bool used = pending && i < n.Options.Length;
                Surface.Show(options[i], used);
                if (used) options[i].text = keys ? Key((i + 1).ToString(), n.Options[i]) : n.Options[i];
            }
            Surface.Show(reply, answered);
            if (answered) { reply.text = (n.Received ? words.Arrived : words.Sent) + n.Answer; reply.style.color = n.Received ? Colors[(int)LiveNotes.Kind.Success] : Surface.White; }
            // A key that does nothing now is never named.
            bool stays = n.Type == LiveNotes.Kind.Action || n.Type == LiveNotes.Kind.Critical, mouse = pending && !keys;
            Surface.Show(hint, !answered && stays && (mouse || close));
            hint.text = mouse ? words.Mouse : Key(".", pending ? words.Skip : words.Close);
        }
        // The menu's mouse on this card: 1.. an answer, 0 nothing.
        internal int Hit(Vector2 pixel)
        {
            if (!Shown || !Alive || window.style.display != DisplayStyle.Flex || buttons.style.display != DisplayStyle.Flex) return 0;
            var point = RuntimePanelUtils.ScreenToPanel(root.panel, pixel);
            for (int i = 0; i < options.Length; i++)
                if (options[i].style.display == DisplayStyle.Flex && options[i].worldBound.Contains(point)) return i + 1;
            return 0;
        }
        public void Dispose()
        {
            if (host) { host.SetActive(false); Object.Destroy(host); }
            if (panel) Object.Destroy(panel);
            host = null; document = null; root = stack = window = null; panel = null; shown = false;
        }
    }
}
