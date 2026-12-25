using System.Collections.Generic;

namespace PhoenixGlobalIllumination
{
    // 0.1.1 where the owner was in the menu. It lives as long as the game runs and is neither saved nor shared.
    internal static class MenuState
    {
        internal static int Category;
        internal static bool Sharing;
        static readonly Dictionary<string,int> scroll=new Dictionary<string,int>();
        internal static int Scroll(string page)=>scroll.TryGetValue(page,out int v)?v:0;
        internal static void Keep(string page,int first)=>scroll[page]=first;
        internal static void Clear(){Category=0;Sharing=false;scroll.Clear();}
    }

    // 0.1.1 the menu is open until the owner closes it. Losing the window, or the game's own pause screen (the game
    // pauses 0.5 s after the focus is lost), only sets it aside. No engine calls, so the rules are tested offline.
    internal sealed class MenuLife
    {
        // Run: take input. Idle: visible, no input. Suspend: hide and give the input back. Resume: show and take it again.
        // 0.1.3 Walk: visible, the player walks and looks around. Back: the menu takes the mouse again.
        internal enum Do { Run, Idle, Suspend, Resume, Close, Walk, Back }
        internal const int MaxLosses=10;
        internal const double LossSeconds=5;
        bool settle, turning; // turning: the right button is down, the change comes when every button is up
        int losses;
        double since;
        internal bool Suspended {get;private set;}
        internal bool Walking {get;private set;}
        internal void Opened(){Suspended=Walking=settle=turning=false;losses=0;since=0;}
        internal void Aside(){Suspended=true;Walking=turning=false;}

        // owner: the game's text input belongs to this menu; free: to nobody; gameplay: the player's keys reach the game;
        // held: a mouse button is down. right: the right button went down in this frame. left: the left button is down.
        internal Do Next(bool focused,bool paused,bool owner,bool free,bool gameplay,bool held,double now,bool right=false,bool left=false)
        {
            if(Suspended)
            {
                // gameplay is true only after all keys were released, so nothing that closed the pause screen acts here.
                if(!focused || paused || !free || !gameplay)return Do.Idle;
                Suspended=false;settle=true;return Do.Resume;
            }
            if(Walking)
            {
                // The game or another window needs the input: the same way back as from the menu itself.
                if(!focused || paused || !free){Aside();return Do.Suspend;}
                if(right)turning=true;
                if(turning && !held){turning=Walking=false;return Do.Back;}
                return Do.Walk;
            }
            if(!focused)
            {
                settle=true;turning=false;
                if(!paused && owner)return Do.Idle;
                Suspended=true;return Do.Suspend;
            }
            if(paused || !owner || gameplay)
            {
                // Something takes the input again and again: end it instead of fighting over it.
                if(now-since>LossSeconds){since=now;losses=0;}
                if(++losses>MaxLosses)return Do.Close;
                turning=false;Suspended=true;return Do.Suspend;
            }
            // The click that brings the window back must not press a control under the pointer.
            if(settle){if(!held)settle=false;return Do.Idle;}
            // Never while the left button drags a slider or the window.
            if(right && !left)turning=true;
            if(turning)
            {
                if(held)return Do.Idle;
                turning=false;Walking=true;return Do.Walk;
            }
            return Do.Run;
        }
    }
}
