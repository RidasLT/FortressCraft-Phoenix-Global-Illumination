using C=InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    // Read-only: graphics memory that the GI pass owns now, for the Diagnostics page.
    public sealed partial class NativeObserver
    {
        internal string MemoryText=>owned==null?"0 MiB":System.FormattableString.Invariant($"{owned.Bytes/1048576.0:F0} MiB of {C.GiMemoryBudgetBytes>>20} MiB budget");
    }
}
