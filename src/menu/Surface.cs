using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace PhoenixGlobalIllumination
{
    // Retained Toolkit surface. PhoenixInput is the sole pointer source; no duplicate legacy events.
    internal sealed class Surface : IDisposable
    {
        internal static readonly Color Ink = new Color(.045f, .054f, .067f, .985f), Card = new Color(.082f, .096f, .115f),
            Line = new Color(.19f, .215f, .25f), Orange = new Color(1, .43f, .07f), Glow = new Color(.30f, .145f, .065f),
            White = new Color(.96f, .97f, 1), Muted = new Color(.69f, .73f, .79f);
        static readonly Color Red = new Color(1, .33f, .29f); // 0.3.17: refused settings code
        readonly ISection[] sections;
        readonly SettingsShare share; // opened from the footer
        bool sharing;
        ISection Current => sharing ? share : sections[selected];
        readonly List<Label> tabs = new List<Label>();
        readonly List<Row> rows = new List<Row>();
        PanelSettings panel;
        GameObject host;
        UIDocument document;
        VisualElement root, window, header, viewport, content, rail, thumb;
        Label status, reset, exit, shareTab, mod, keys;
        internal bool Walking; // 0.1.3: the player walks, the rows only show their values
        internal const string KeysMenu="NUM * closes    Right click: walk", KeysWalk="NUM * closes    Right click: menu",
            WalkStatus="Walking. Building, digging and machines are off. Right click returns the mouse to the menu.";
        readonly Parameter master; // 0.1.1 "Mod Enabled"
        readonly Action defaults;
        readonly Func<string> timing;
        int selected, first, wanted, lastCount = -1; // wanted: the owner's scroll position, also while rows are missing
        Row drag;
        bool moving, scrolling;
        Vector2 grab;
        float thumbGrab;
        // Relative travel persists across menu opens, without adding a graphics preference.
        static Vector2? placement;
        readonly List<Row> available = new List<Row>();
        internal Surface(ISection[] modules,SettingsShare share,Func<string> timing,Action defaults,Parameter master) { this.master=master; this.share=share; this.timing=timing; sections = modules; this.defaults=defaults; }
        internal bool Alive => host && document && document.isActiveAndEnabled &&
            document.rootVisualElement == root && root?.panel != null;
        // A panel of its own above every panel of the game, with the theme of the topmost one. Null while the game shows none.
        internal static UIDocument Host(string name, out PanelSettings panel, out GameObject host)
        {
            panel = null; host = null;
            PanelSettings source = null;
            float top = 0;
            foreach (var doc in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var settings = doc.panelSettings;
                if (!doc.isActiveAndEnabled || !settings || settings.targetTexture || settings.targetDisplay != 0) continue;
                top = Mathf.Max(top, settings.sortingOrder);
                if (settings.themeStyleSheet && (!source || settings.sortingOrder > source.sortingOrder)) source = settings;
            }
            if (!source) return null;
            panel = Object.Instantiate(source);
            panel.sortingOrder = top + 1; panel.clearColor = false; panel.clearDepthStencil = false;
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.scale = Layout.Zoom(Screen.width, Screen.height);
            host = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
            host.SetActive(false);
            var document = host.AddComponent<UIDocument>(); document.panelSettings = panel; host.SetActive(true);
            return document;
        }
        internal bool Open()
        {
            document = Host("Phoenix Global Illumination • Menu", out panel, out host);
            root = document ? document.rootVisualElement : null;
            if (root == null) { Dispose(); return false; }
            root.style.flexGrow = 1;
            root.pickingMode = PickingMode.Position;
            window = Box(root, Layout.Width, Layout.Height, Ink, 10);
            window.style.position = Position.Absolute;
            window.style.overflow = Overflow.Hidden;
            Box(window, Layout.Width, Layout.Accent, Orange);
            header = Strip(window, Layout.Width, Layout.Header);
            header.style.paddingLeft = Layout.Pad; header.style.paddingRight = Layout.Pad;
            var grip = Box(header, Layout.Grip, 14, Ink);
            for (int i = 0; i < 3; i++) Box(grip, 13, 2, Muted).style.marginBottom = 3;
            Text(header, "PHOENIX", Layout.Brand, Layout.Title, Orange, true);
            Text(header, "GLOBAL ILLUMINATION", Layout.Product, Layout.Title, White, true);
            Spacer(header);
            Text(header, master.Name, Layout.ModName, Layout.Small, White);
            mod = Chip(header, "", Layout.ModChip);
            mod.style.marginRight = 10;
            exit = Chip(header, "×", Layout.Close);
            var nav = Strip(window, Layout.Width, Layout.Nav);
            nav.style.paddingLeft = Layout.Pad;
            foreach (var module in sections)
            {
                var tab = Chip(nav, module.Title, Layout.Tab);
                tab.style.marginRight = Layout.TabGap;
                tabs.Add(tab);
            }
#if PUBLIC_EDITION
            // The version stands where the Development edition has its third tab, so nothing else moves.
            Spacer(nav);
            var version = Text(nav, VersionText, Layout.Tab, Layout.Small, Muted);
            version.style.unityTextAlign = TextAnchor.MiddleRight; version.style.marginRight = Layout.Pad;
#endif
            viewport = Strip(window, Layout.Width, 0);
            viewport.style.paddingLeft = Layout.Pad;
            viewport.style.overflow = Overflow.Hidden;
            content = Box(viewport, Layout.RowWidth, 0, Ink);
            rail = Box(viewport, Layout.Rail, 0, Line, 4);
            rail.style.marginLeft = Layout.RailGap;
            thumb = Box(rail, Layout.Rail, 0, Orange, 4);
            thumb.style.position = Position.Absolute;
            status = Text(window, "", Layout.Body, Layout.Small, Muted);
            status.style.height = Layout.Status;
            status.style.marginLeft = Layout.Pad;
            status.style.whiteSpace = WhiteSpace.Normal; // hints and Share messages may use both lines
            var footer = Strip(window, Layout.Width, Layout.Footer);
            footer.style.paddingLeft = Layout.Pad; footer.style.paddingRight = Layout.Pad;
            shareTab=Chip(footer,"Share Settings",Layout.Share);
            Show(shareTab,share!=null);
            keys=Text(footer,KeysMenu,Layout.Key,Layout.Small,Muted);keys.style.marginLeft=12;
            Spacer(footer);
            reset = Chip(footer, "Restore Game Defaults", Layout.Defaults);
            sharing = MenuState.Sharing && share != null;
            Select(Mathf.Clamp(MenuState.Category, 0, sections.Length - 1));
            return true;
        }

        void PositionWindow(Vector2 point, bool down, bool held, int bodyHeight)
        {
            float height = Layout.Fixed + bodyHeight;
            var travel = new Vector2(Mathf.Max(0, Screen.width / panel.scale - Layout.Width),
                                     Mathf.Max(0, Screen.height / panel.scale - height));
            if (down && header.worldBound.Contains(point))
            {
                moving = true;
                grab = point - window.worldBound.position;
            }
            if (!held) moving = false;
            if (moving)
            {
                var to = point - grab;
                placement = new Vector2(Mathf.Clamp01(to.x / Mathf.Max(1, travel.x)),
                                        Mathf.Clamp01(to.y / Mathf.Max(1, travel.y)));
            }
            var pos = placement.HasValue ? Vector2.Scale(placement.Value, travel)
                : new Vector2(Mathf.Max(0, travel.x - 24), travel.y * .5f);
            window.style.left = pos.x;
            window.style.top = pos.y;
            window.style.height = height;
        }

        void Scroll(Vector2 point, bool down, bool held, int visible, int height)
        {
            int extra = available.Count - visible;
            viewport.style.height = content.style.height = rail.style.height = height;
            Show(rail, extra > 0);
            if (extra <= 0) { scrolling = false; first = 0; return; }
            first = Mathf.Clamp(wanted, 0, extra);
            int before = first;
            float size = Mathf.Max(24, height * (float)visible / available.Count);
            if (down && rail.worldBound.Contains(point))
            {
                scrolling = true;
                thumbGrab = thumb.worldBound.Contains(point) ? point.y - thumb.worldBound.yMin : size / 2;
            }
            if (!held) scrolling = false;
            if (scrolling)
            {
                float offset = point.y - rail.worldBound.yMin - thumbGrab;
                first = Mathf.RoundToInt(extra * Mathf.Clamp01(offset / (height - size)));
            }
            else if (!held && viewport.worldBound.Contains(point))
            {
                float wheel = PhoenixInput.MouseScrollDelta.y;
                if (wheel != 0) first += wheel > 0 ? -1 : 1;
            }
            first = Mathf.Clamp(first, 0, extra);
            if (first != before) MenuState.Keep(Page, wanted = first);
            thumb.style.height = size;
            thumb.style.top = first * (height - size) / extra;
        }

        // Scale Toolkit text, geometry and pointer coordinates together.
        string Page => sharing ? "Share Settings" : sections[selected].Title;
        // Set aside while the game shows its pause screen; the window itself stays.
        // The pointer is on the menu window, so nothing behind it may take the click.
        internal bool Over(Vector2 pixel) => Alive && window.worldBound.Contains(RuntimePanelUtils.ScreenToPanel(root.panel, pixel));
        internal void Visible(bool on) { if (window != null) Show(window, on); }
        internal static VisualElement Box(VisualElement parent, int w, int h, Color color, int radius = 0)
        {
            var v = new VisualElement(); parent.Add(v);
            v.style.width = w; v.style.height = h; v.style.flexShrink = 0; v.style.backgroundColor = color;
            Round(v, radius); return v;
        }
        static void Round(VisualElement v, int r)
        {
            v.style.borderBottomLeftRadius = v.style.borderBottomRightRadius = v.style.borderTopLeftRadius = v.style.borderTopRightRadius = r;
        }
        internal static VisualElement Strip(VisualElement parent, int w, int h)
        {
            var v = Box(parent, w, h, Ink);
            v.style.flexDirection = FlexDirection.Row; v.style.alignItems = Align.Center; return v;
        }
        internal static void Spacer(VisualElement p) { var v = new VisualElement(); v.style.flexGrow = 1; p.Add(v); }
        internal static Label Text(VisualElement p, string text, int width, int size, Color color, bool bold = false)
        {
            var v = new Label(text); p.Add(v); v.style.width = width; v.style.height = 26; v.style.flexShrink = 0;
            v.style.fontSize = size; v.style.color = color; v.style.unityTextAlign = TextAnchor.MiddleLeft;
            v.style.marginTop = v.style.marginBottom = v.style.marginLeft = v.style.marginRight = 0;
            v.style.whiteSpace = WhiteSpace.NoWrap; v.style.overflow = Overflow.Hidden;
            if (bold) v.style.unityFontStyleAndWeight = FontStyle.Bold;
            return v;
        }
        internal static Label Chip(VisualElement p, string text, int width)
        {
            var v = Text(p, text, width, Layout.Chip, White, true); v.style.backgroundColor = Line;
            v.style.unityTextAlign = TextAnchor.MiddleCenter; Round(v, 6); return v;
        }
        static void Paint(Label chip, Vector2 point, bool active = false)
        {
            bool hover = chip.worldBound.Contains(point);
            chip.style.backgroundColor = hover ? Orange : active ? Glow : Card;
            chip.style.color = hover ? Ink : active ? Orange : White;
        }
        sealed class Row
        {
            int previous = int.MinValue;
            internal readonly Parameter Parameter;
            internal readonly VisualElement LineBox, Track, Fill, Thumb, Marker, Undo;
            const int Span=Layout.Track, Knob=Layout.Knob;
            internal bool Hint(Vector2 point)=>Undo!=null && LineBox.worldBound.Contains(point);
            internal static void Arrow(MeshGenerationContext context)
            {
                var pen=context.painter2D;
                Vector2 At(float x,float y)=>new Vector2(x,y)*.65f;
                pen.strokeColor=White;pen.lineWidth=1.8f;pen.BeginPath();
                pen.MoveTo(At(12,16));pen.LineTo(At(28,16));
                pen.BezierCurveTo(At(41,16),At(41,32),At(28,32));
                pen.LineTo(At(18,32));pen.Stroke();
                pen.BeginPath();pen.MoveTo(At(20,8));pen.LineTo(At(12,16));
                pen.LineTo(At(20,24));pen.Stroke();
            }
            internal readonly Label Applied, Value, Caption;
            internal Row(VisualElement parent, Parameter p)
            {
                Parameter = p; LineBox = Strip(parent, Layout.RowWidth, Layout.Row - Layout.Gap);
                LineBox.style.marginBottom = Layout.Gap;
                LineBox.style.backgroundColor = Card; Round(LineBox, 6);
                LineBox.style.paddingLeft = Layout.Indent; LineBox.style.paddingRight = Layout.Edge;
                if(p.Heading)
                {
                    LineBox.style.backgroundColor=Color.clear;LineBox.style.alignItems=Align.FlexEnd;
                    Caption=Text(LineBox,p.Name,Layout.Heading,Layout.Chip,Muted);
                }
                else if(p.Button!=null)Caption=Text(LineBox,p.Name,Layout.ButtonName,Layout.Main,White,true);
                else if(p.Wide)Caption=Text(LineBox,p.Name,Layout.WideName,Layout.Chip,White);
                else Caption=Text(LineBox, p.Name, Layout.Name, Layout.Main, White, true);
                bool arrow=p.IsSwitch && p.ResetOne!=null && (p.Tooltip!=null || p.Name.StartsWith("GI ",StringComparison.Ordinal));
                Applied = Text(LineBox, "", p.Wide?Layout.WideApplied:p.Diagnostic?Layout.Info:p.Button!=null?Layout.ButtonApplied:p.IsSwitch?Layout.SwitchApplied:Layout.Applied, Layout.Small, Muted);
                if(p.Diagnostic)return;
                if (p.IsSwitch || p.Cycle)
                {
                    Spacer(LineBox);
                    Value = Chip(LineBox, p.Button ?? "", p.Cycle?Layout.Cycle:p.Button!=null?Layout.Button:Layout.Value);
                    if(p.Button==null)Value.style.marginRight = 6;
                    if(arrow || p.ResetOne!=null && p.Name.StartsWith("GI ",StringComparison.Ordinal)){
                        Undo=Box(LineBox,Layout.Undo,28,Ink,5);
                        Undo.generateVisualContent+=Arrow;
                    }
                    else if(p.Button==null)Box(LineBox,Layout.Undo,28,Color.clear); // keeps the columns
                }
                else
                {
                    Applied.style.display = DisplayStyle.None;
                    Track = Box(LineBox, Span, Layout.Row-Layout.Gap, Card);
                    Track.style.justifyContent = Justify.Center;
                    var rail = Box(Track, Span, 5, Line, 3);
                    Fill = Box(rail, Span, 5, Orange, 3);
                    Thumb = Box(Track, Knob, Knob, White, Knob/2);
                    Thumb.style.position = Position.Absolute; Thumb.style.top = (Layout.Row-Layout.Gap-Knob)/2f;
                    if(p.Native!=null)
                    {
                        Marker=Box(Track,10,6,Color.clear);
                        Marker.style.position=Position.Absolute;Marker.style.top=2;
                        Marker.style.alignItems=Align.Center;
                        for(int n=3;n>0;n--)Box(Marker,3*n,2,White);
                    }
                    Spacer(LineBox);
                    Value = Text(LineBox, "", Layout.Value, Layout.Main, White, true);
                    Value.style.unityTextAlign = TextAnchor.MiddleCenter;
                    Value.style.marginRight = 6;
                    if(p.ResetOne!=null)
                    {
                        Undo=Box(LineBox,Layout.Undo,28,Ink,5);
                        Undo.generateVisualContent+=Arrow;
                    }
                }
            }
            internal void Refresh(Reading r, Vector2 point)
            {
                LineBox.style.opacity = Parameter.Diagnostic || r.Enabled ? 1 : .48f;
                if (Applied.text != r.Applied) Applied.text = r.Applied;
                if(Parameter.Diagnostic)return;
                if(Parameter.ResetEffect!=null)
                    Caption.style.color=Caption.worldBound.Contains(point) || r.Applied=="Override"?Orange:White;
                if(Parameter.Cycle)
                {
                    Value.text=Parameter.Format(r.Value)+" >"; Paint(Value,point,true);return;
                }
                if(Parameter.Button!=null){Paint(Value,r.Enabled?point:new Vector2(-1,-1),r.Enabled);return;}
                if (Parameter.IsSwitch)
                {
                    Value.text = r.Value == 1 ? "ON" : "OFF";
                    Paint(Value, point, r.Value == 1);
                }
                else
                {
                    float t = Mathf.InverseLerp(Parameter.Min, Parameter.Max, r.Value);
                    if (previous != r.Value) Value.text = Parameter.Format!=null?Parameter.Format(r.Value):r.Value + Parameter.Unit;
                    previous = r.Value;
                    Fill.style.width = Length.Percent(100 * t); Thumb.style.left = (Span-Knob) * t;
                    if(Marker!=null)
                    {
                        int native=Parameter.Native();
                        Marker.style.left=(Knob-10)/2f+(Span-Knob)*Mathf.InverseLerp(Parameter.Min,Parameter.Max,native);
                        bool changed=r.Value!=native || r.Applied=="Override";
                        Value.style.color=changed?Orange:White;
                        Caption.style.color=changed || (Parameter.ResetEffect!=null && Caption.worldBound.Contains(point))?Orange:White;
                        Undo.style.backgroundColor=Undo.worldBound.Contains(point)?Glow:Ink;
                    }
                }
            }
        }
        void Select(int index)
        {
            drag = null; lastCount = -1; selected = index;
            MenuState.Category = index; MenuState.Sharing = sharing;
            first = wanted = MenuState.Scroll(Page); content.Clear(); rows.Clear();
            scrolling = false;
            foreach (var p in Current.Parameters) rows.Add(new Row(content, p));
        }
#if PUBLIC_EDITION
        internal const string VersionText="Version "+Release.Version+Release.Build;
#endif
        internal const string ModOff="Mod is OFF: native image, no GI work, settings kept.    /    ";
        internal static void Show(VisualElement v, bool on) => v.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        internal bool Update(Vector2 pixel, bool down, bool held)
        {
            float zoom = Layout.Zoom(Screen.width, Screen.height);
            if (!Mathf.Approximately(panel.scale, zoom)) panel.scale = zoom;
            var point = RuntimePanelUtils.ScreenToPanel(root.panel, pixel);
            Paint(exit, point); Paint(reset, point, true);
            if (down && exit.worldBound.Contains(point)) return false;
            bool modOn = master.Read().Value == 1;
            if (down && mod.worldBound.Contains(point)) { drag = null; down = false; master.Set(modOn ? 0 : 1); modOn = master.Read().Value == 1; }
            mod.text = modOn ? "ON" : "OFF"; Paint(mod, point, modOn);
            if(share!=null)
            {
                Paint(shareTab,point,sharing);
                if(down && !sharing && shareTab.worldBound.Contains(point)){sharing=true;down=false;Select(selected);}
            }
            for (int i = 0; i < tabs.Count; i++)
            {
                Paint(tabs[i], point, i == selected && !sharing);
                if (down && (i != selected || sharing) && tabs[i].worldBound.Contains(point)) { sharing=false; Select(i); down = false; }
            }
            var module = Current;
            if (down && reset.worldBound.Contains(point)) { drag = null; defaults(); down = false; }
            available.Clear();
            foreach (var row in rows)
            {
                if (row.Parameter.Read().Supported) available.Add(row);
                else Show(row.LineBox, false);
            }
            const int visible = Layout.Rows, pitch = Layout.Row, bodyHeight = visible * pitch;
            bool changed = lastCount != available.Count;
            lastCount = available.Count;
            PositionWindow(point, down, held, bodyHeight);
            Scroll(point, down && !moving && !changed, held, visible, bodyHeight);
            if (!held || !available.Contains(drag)) drag = null;
            Parameter hint=null;
            for (int i = 0; i < available.Count; i++)
            {
                var row = available[i];
                bool shown = i >= first && i < first + visible;
                Show(row.LineBox, shown);
                if (!shown) continue;
                var p = row.Parameter; var state = p.Read();
                int prior=state.Value;
                if(row.Hint(point))hint=p;
                if(down && !moving && !scrolling && !changed && row.Undo!=null && modOn && row.Undo.worldBound.Contains(point))
                {
                    drag=null;down=false;p.ResetOne();
                }
                if (down && !moving && !scrolling && !changed && state.Enabled)
                {
                    if(p.ResetEffect!=null && row.Caption.worldBound.Contains(point))p.ResetOne();
                    else if(p.Cycle){if(row.Value.worldBound.Contains(point))p.Set(state.Value>=p.Max?p.Min:state.Value+1);}
                    else if (p.IsSwitch && row.Value.worldBound.Contains(point)) p.Set(1 - state.Value);
                    else if (!p.IsSwitch && row.Track.worldBound.Contains(point)) drag = row;
                }
                if (row == drag && state.Enabled)
                {
                    var rect = row.Track.worldBound;
                    float t = Mathf.InverseLerp(rect.xMin + Layout.Knob / 2f, rect.xMax - Layout.Knob / 2f, point.x); // the knob follows the pointer
                    p.Set(Mathf.RoundToInt(Mathf.Lerp(p.Min, p.Max, t)));
                }
                var actual=p.Read();
                row.Refresh(actual, point);
                if(!sharing && module.Title!="Eye Adaptation" && actual.Value!=prior) // exposure fields log themselves
                    ModLog.Write($"{module.Title}/{p.Name} previousUI={prior} requestedUI={actual.Value} target=player session frame={Time.frameCount} {timing()}");
            }
            string help=Walking?KeysWalk:KeysMenu;
            if(keys.text!=help){keys.text=help;keys.style.color=Walking?Orange:Muted;}
            string current = module.Status;
            if(Walking)current=WalkStatus;
            else if(hint!=null)current=hint.Name+"    /    Default: "+(hint.NativeLabel?.Invoke()??hint.Display(hint.Native()))+(hint.Tooltip==null?"":"    /    "+hint.Tooltip())+"    /    Reset one";
            else if(!modOn && !sharing)current=ModOff+timing();
            if (status.text != current) status.text = current;
            status.style.color = sharing && share.Warning ? Red : Muted;
            return true;
        }
        public void Dispose()
        {
            if (host) { host.SetActive(false); Object.Destroy(host); }
            if (panel) Object.Destroy(panel);
            host = null; document = null; root = null; panel = null; drag = null;
            tabs.Clear(); rows.Clear(); available.Clear();
        }
    }
}

