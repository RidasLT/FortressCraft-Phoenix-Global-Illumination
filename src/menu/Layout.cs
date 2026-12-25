using System;

namespace PhoenixGlobalIllumination
{
    // 0.1.1 menu dimensions in panel units, one place for the window and its offline layout test.
    internal static class Layout
    {
        internal const int Width=624, Pad=12, Body=Width-2*Pad;
        internal const int Accent=3, Header=44, Nav=38, Status=40, Footer=42;
        internal const int Fixed=Accent+Header+Nav+Status+Footer;
        internal const int Row=36, Gap=3, Rows=11, Rail=8, RailGap=6;
        internal const int RowWidth=Body-Rail-RailGap; // rows keep this width with and without a scroll bar
        internal const int Height=Fixed+Rows*Row;
        // Text sizes: window title, row names and values, tabs and buttons, details.
        internal const int Title=16, Main=15, Chip=14, Small=13;
        // Row columns. Every slider starts at Indent+Name, every value and switch ends before the reset arrow.
        internal const int Indent=10, Name=196, Track=240, Value=78, Undo=34, Edge=8;
        internal const int Knob=14, Applied=130, Cycle=96, Info=364, Heading=540;
        internal const int SwitchApplied=240; // switches have no slider, so their state text may be longer
        internal const int ButtonName=300, Button=104, ButtonApplied=130, WideName=246, WideApplied=314;
        // Header, tabs and footer.
        internal const int Grip=22, Brand=80, Product=230, ModName=92, ModChip=50, Close=30;
        internal const int TabGap=6, Tab=(Body-2*TabGap)/3, Share=120, Key=250, Defaults=176;

#if !PUBLIC_EDITION
        // 0.1.5 the Live Message card and the strip below it: bottom centre, directly above the game's own hotbar. The game draws
        // that bar 1:1 below 1440 lines and 2:1 from there on, less on a short or narrow screen; its top is 177 units above the
        // lower edge. On a narrow screen a square slot as high as the bar stands on top of it.
        internal const int Card=620, CardPad=14, CardStripe=5, CardBody=Card-2*CardPad-CardStripe, CardText=18, CardOption=16;
        internal const int CardTitle=200, CardSender=170, CardGap=8, CardChip=14, CardDot=8, CardAnswer=34, CardStrip=28, CardPadY=10;
        internal const int CardMost=305; // height with three lines of text and two rows of answers
        internal static float Hotbar(float width,float height)=>Math.Min((height>=1440?2:1)*Math.Min(1,height/1080f),width/932f);
        internal static float CardLeft(float width,float zoom)=>(width/zoom-Card)/2;
        internal static float CardBottom(float width,float height){float bar=Hotbar(width,height);return (width<1238*bar?340:177)*bar+height/90f;} // pixels
        // Read from a chair, not up close: 17 pixel text at 1080 lines, 21 at 1440, 31 at 2160. The longest message ends below the
        // middle of the screen, where the game aims, as long as the text stays readable.
        internal static float CardZoom(float width,float height)
        {
            float lines=Math.Min(height,width*9f/16f);
            float zoom=Math.Min(.95f+(lines-1080f)*(.8f/1080f),(height/2-CardBottom(width,height))/CardMost);
            return Math.Min(Math.Max(.8f,zoom),(width-16f)/Card);
        }
#endif

        // Slower than the resolution: text stays readable at 1080 lines and does not fill the screen at 2160.
        // 1080: 0.82, 1440: 0.95, 2160: 1.20. A small or narrow window shrinks the menu until it fits.
        internal static float Zoom(float width,float height)
        {
            float lines=Math.Min(height,width*9f/16f);
            float zoom=.82f+(lines-1080f)*(.38f/1080f);
            return Math.Max(.1f,Math.Min(zoom,Math.Min((width-16f)/Width,(height-16f)/Height)));
        }
    }
}
