using System.Runtime.Versioning;
using Hexa.NET.GLFW;
using RenderDemo.Platform.Macos;
using SharpMetal.Metal;
using SharpMetal.QuartzCore;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

[SupportedOSPlatform("macos")]
public sealed class MetalBackend : IRenderBackend
{
    private ImpellerContext _context;
    private MTLDevice _device;
    private CAMetalLayer _metalLayer;
    private NsView _view = null!;

    public MetalBackend(MTLDevice device)
    {
        _device = device;
        GLFW.WindowHint(GLFW.GLFW_CLIENT_API, GLFW.GLFW_NO_API);
    }

    public unsafe bool InitializeContext(GLFWwindowPtr window)
    {
        var cocoaView = (nint)GLFW.GetCocoaView(window);
        if (cocoaView == IntPtr.Zero)
            return false;

        _metalLayer = new CAMetalLayer
        {
            Device = _device,
            PixelFormat = MTLPixelFormat.BGRA8Unorm,
            MaximumDrawableCount = 3,
            FramebufferOnly = true
        };

        _context = Impeller.ContextCreateMetalNew(Impeller.GetVersion());
        if (_context.IsNull)
            return false;

        _view = new NsView(cocoaView)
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
        if (drawable == IntPtr.Zero)
            return;

        using var surface =
            Impeller.SurfaceCreateWrappedMetalDrawableNew(_context, drawable);
        if (surface.IsNull)
            return;

        surface.DrawDisplayList(displayList);
        surface.Present();
    }

    public void Dispose()
    {
        _view.Layer = default;
        _device.Dispose();
        _metalLayer.Dispose();
        _context.Dispose();
    }
}