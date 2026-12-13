using System.Runtime.Versioning;
using SharpMetal.ObjectiveCCore;
using SharpMetal.QuartzCore;

namespace RenderDemo.Platform.Macos;

[SupportedOSPlatform("macos")]
public class NsView(IntPtr nativePtr)
{
    public bool WantsLayer
    {
        get => ObjectiveC.bool_objc_msgSend(nativePtr, "wantsLayer");
        set => ObjectiveC.objc_msgSend(nativePtr, "setWantsLayer:", value);
    }

    public CAMetalLayer Layer
    {
        get => new(ObjectiveC.IntPtr_objc_msgSend(nativePtr, "layer"));
        set => ObjectiveC.objc_msgSend(nativePtr, "setLayer:", value);
    }
}