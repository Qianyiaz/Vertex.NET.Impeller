using System.Runtime.Versioning;
using RenderDemo.Platform.Macos;
using SharpMetal.Metal;
using SharpMetal.QuartzCore;
using Vertex.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

[SupportedOSPlatform("macos")]
public sealed class MetalBackend : IRenderBackend
{
    private ImpellerContext _context;
    private MTLDevice _device;
    private CAMetalLayer _metalLayer;
    private NsView? _view;

    public MetalBackend(MTLDevice device)
    {
        _device = device;
        Glfw.WindowHint(GlfwWindowHintEnum.GlfwClientApi, GlfwClientApi.GlfwNoApi);
    }

    public bool InitializeContext(WindowPtr window)
    {
        _metalLayer = new CAMetalLayer
        {
            Device = _device,
            PixelFormat = MTLPixelFormat.BGRA8Unorm,
            MaximumDrawableCount = 3,
            FramebufferOnly = true,
            DisplaySyncEnabled = true
        };

        _context = Impeller.ContextCreateMetalNew(Impeller.GetVersion());
        if (_context.IsNull)
            return false;

        _view = new NsView(window.GetCocoaView())
        {
            WantsLayer = true,
            Layer = _metalLayer
        };
        return true;
    }

    public void Resize(int width, int height)
    {
        // CAMetalLayer is the backing layer of the NSView; Cocoa updates its
        // bounds / contentsScale / drawableSize automatically on view resize,
        // so no manual work is required here.
    }

    public void RenderFrame(ImpellerDisplayList displayList)
    {
        var drawable = _metalLayer.NextDrawable;
        if (drawable.NativePtr == 0) return;

        using var surface = _context.SurfaceCreateWrappedMetalDrawableNew(drawable);
        if (surface.IsNull) return;

        surface.DrawDisplayList(displayList);
        surface.Present();
    }

    public void Dispose()
    {
        _view?.Layer = default;
        _context.Dispose();
        _metalLayer.Dispose();
        _device.Dispose();
    }
}
