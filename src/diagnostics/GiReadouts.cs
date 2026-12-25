using System;
using System.Collections.Generic;
using PhoenixGlobalIllumination;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using C=InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    // 0.1.3: read-only rows of the Diagnostics page. A value that cannot be measured says N/A; nothing is estimated.
    public sealed partial class NativeObserver
    {
        internal string HdrText=>Hdr(pass?.SeenColour ?? GraphicsFormat.None);
        internal static string Hdr(GraphicsFormat f)
        {
            if(f==GraphicsFormat.None)return "N/A (no frame yet)";
            string bits=f==GraphicsFormat.B10G11R11_UFloatPack32?"32-bit":f==GraphicsFormat.R16G16B16A16_SFloat?"64-bit":f.ToString();
            return bits+(Diagnostic.AcceptsColour(f)?", supported":", not supported: GI stays off");
        }
        string RaysText=>owned==null?rays+" rays, "+C.GiResolutionPercent[resolution]+"% (not running)":
            FormattableString.Invariant($"{rays} rays, {C.GiResolutionPercent[owned.TraceMode]}% = {C.GiTraceExtent(owned.Width,owned.TraceMode)}x{C.GiTraceExtent(owned.Height,owned.TraceMode)}");
        string LightsText=>!giEnabled?"GI OFF":FormattableString.Invariant($"{lights.Count} of {C.GiMaxLights} used, {lights.Found} found, {lights.OverCap} over the limit");
        string RangeText=>FormattableString.Invariant($"{settings.TraceCells:F0} m; full to {VoxelWindow.FadeStart:F0} m, ends at {VoxelWindow.FadeEnd:F0} m");
        string PassText=>lastGiMs>0?FormattableString.Invariant($"{lastGiMs:F2} ms"):
            lastOnMs>0 && lastOffMs>0?FormattableString.Invariant($"N/A; frame with GI {lastOnMs:F1}, without {lastOffMs:F1} ms"):"N/A (frame with and without GI: not measured)";
        string cpuShort="N/A";

        // Frames of the last half second. Smooth Motion or another driver function adds frames that no game can see.
        int fpsFrames; double fpsSince; string fpsText="N/A";
        void CountFrame()
        {
            double now=Time.realtimeSinceStartupAsDouble;
            fpsFrames++;
            if(now-fpsSince<.5)return;
            if(fpsSince>0 && now-fpsSince<2)fpsText=FormattableString.Invariant($"{fpsFrames/(now-fpsSince):F1} FPS, {1000*(now-fpsSince)/fpsFrames:F1} ms");
            fpsSince=now;fpsFrames=0;
        }
        IReadOnlyList<Parameter> readouts;
        internal IReadOnlyList<Parameter> Readouts()
        {
            Parameter Info(string name,Func<string> read)=>new Parameter(name,()=>new Reading(true,false,0,read()),_=>{}){Diagnostic=true};
            return readouts??=new[]{
                Info("Frame rate",()=>fpsText),
                Info("GI pass, GPU",()=>PassText),
                Info("GI work, CPU",()=>giEnabled?cpuShort:"GI OFF"),
                Info("GI quality in use",()=>RaysText),
                Info("GI lights",()=>LightsText),
                Info("Trace / coverage",()=>RangeText),
                Info("HDR color buffer",()=>HdrText),
                Info("Total VRAM",()=>"N/A in the released game")};
        }
    }
}
