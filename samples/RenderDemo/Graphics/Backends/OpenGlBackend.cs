using Hexa.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

public sealed class OpenGlBackend : IRenderBackend
{
    private ImpellerContext _context;
    private ImpellerSurface _surface;
    private GLFWwindowPtr _window;

    public OpenGlBackend()
    {
        GLFW.WindowHint(GLFW.GLFW_CONTEXT_VERSION_MAJOR, 3);
        GLFW.WindowHint(GLFW.GLFW_CONTEXT_VERSION_MINOR, 1);
        GLFW.WindowHint(GLFW.GLFW_CLIENT_API, GLFW.GLFW_OPENGL_ES_API);
    }

    public unsafe bool InitializeContext(GLFWwindowPtr window)
    {
        _window = window;

        GLFW.MakeContextCurrent(window);
        GLFW.SwapInterval(1); // V-sync On

        _context = Impeller.ContextCreateOpenGLESNew(Impeller.GetVersion(), GlProcAddressCallback, null);
        return !_context.IsNull;
    }

    public void Resize(int width, int height)
    {
        if (width <= 0 || height <= 0)
            return;

        if (!_surface.IsNull)
            _surface.Dispose();

        _surface = _context.SurfaceCreateWrappedFboNew(
            0u,
            ImpellerPixelFormat.PixelFormatRgba8888,
            new ImpellerISize { Width = width, Height = height });
    }

    public void RenderFrame(ImpellerDisplayList displayList)
    {
        _surface.DrawDisplayList(displayList);
        GLFW.SwapBuffers(_window);
    }

    public void Dispose()
    {
        _surface.Dispose();
        _context.Dispose();
        GLFW.MakeContextCurrent(default);
    }

    private static unsafe void* GlProcAddressCallback(byte* procName, void* _) =>
        GLFW.GetProcAddress(procName);
}