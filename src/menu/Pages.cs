using System;
using System.Collections.Generic;

namespace PhoenixGlobalIllumination
{
    // The three categories: Global Illumination, Eye Adaptation (with Natural Vision), Diagnostics. The Public edition has the first two.
    public sealed partial class PhoenixGlobalIlluminationMod
    {
#if !PUBLIC_EDITION
        internal sealed class Page:ISection
        {
            readonly Func<string> status;
            readonly Action reset;
            public string Title{get;}
            public string Status=>status();
            public IReadOnlyList<Parameter> Parameters{get;}
            internal Page(string title,Func<string> status,Action reset,List<Parameter> parameters)
            {Title=title;this.status=status;this.reset=reset;Parameters=parameters;}
            public void RestoreDefaults()=>reset();
        }
        internal static Parameter Info(string name,Func<string> read)=>new Parameter(name,
            ()=>new Reading(true,false,0,read()),_=>{}){Diagnostic=true};
#endif
        internal ISection[] MenuPages(ISection giSection)
        {
            var pages=new List<ISection>();
            if(giSection!=null)pages.Add(giSection);
            pages.Add(exposurePanel.Section);
#if !PUBLIC_EDITION
            pages.Add(new Page("Diagnostics",()=>"Development tools. GI View is never stored.",RestoreDefaults,DiagnosticParameters(giSection,development,stay,
                exposurePanel,()=>gi?gi.MemoryText:"Unavailable",(giSection as PhoenixUltraGI.NativeObserver)?.Readouts())));
#endif
            return pages.ToArray();
        }
#if !PUBLIC_EDITION
        // Live Tuning with Stay Still, the GI view selector, then read-only values that the GI and exposure modules already have.
        internal static List<Parameter> DiagnosticParameters(ISection giSection,Parameter development,Parameter stay,ExposurePanel panel,Func<string> memory,
            IReadOnlyList<Parameter> readouts=null)
        {
            var rows=new List<Parameter>();
            if(development!=null)rows.Add(development);
            if(stay!=null)rows.Add(stay);
            if(giSection is IDiagnosticRows d && d.DiagnosticRows!=null)rows.AddRange(d.DiagnosticRows);
            rows.Add(Info("GI status",()=>giSection==null?"Unavailable":giSection.Status));
            rows.Add(Info("GPU frame time",()=>panel.Timing));
            if(readouts!=null)rows.AddRange(readouts);
            rows.Add(Info("GI memory",memory));
            rows.Add(Info("Exposure",()=>panel.ExposureText()));
            rows.Add(Info("Natural Vision",()=>panel.VisionText));
            return rows;
        }
#endif
    }
}
