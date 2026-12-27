using Vertex.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

public sealed class OpenGlBackend : IRenderBackend
{
    private ImpellerContext _context;
    private ImpellerSurface _surface;
    private WindowPtr _window;

    public OpenGlBackend()
    {
        Glfw.WindowHint(GlfwWindowHintInt.GlfwContextVersionMajor, 3);
        Glfw.WindowHint(GlfwWindowHintInt.GlfwContextVersionMinor, 1);
        Glfw.WindowHint(GlfwWindowHintEnum.GlfwClientApi, GlfwClientApi.GlfwOpenglEsApi);
        Glfw.WindowHint(GlfwWindowHintInt.GlfwSamples, 4);
    }

    public unsafe bool InitializeContext(WindowPtr window)
    {
        _window = window;

        _window.MakeContextCurrent();
        Glfw.SwapInterval(true); // V-sync On

        _context = Impeller.ContextCreateOpenGLESNew(Impeller.GetVersion(), (procName, _) => Glfw.GetProcAddress(procName), null);
        return !_context.IsNull;
    }

    public void Resize(int width, int height)
    {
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
        _window.SwapBuffers();
    }

    public void Dispose()
    {
        _surface.Dispose();
        _context.Dispose();
        Glfw.DetachContextCurrent();
    }
}
