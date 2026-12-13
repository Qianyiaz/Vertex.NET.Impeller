using Hexa.NET.GLFW;
using RenderDemo.Graphics;
using RenderDemo.Platform.Win32;
using RenderDemo.Scenes;
using Vertex.NET.Impeller;

namespace RenderDemo.Windowing;

/// <summary>
///     GLFW-backed implementation of <see cref="IApplication" /> that renders using
///     Impeller via a pluggable <see cref="IRenderBackend" /> (Vulkan / OpenGL ES / ...).
/// </summary>
/// <remarks>
///     Lifecycle:
///     <list type="number">
///         <item><see cref="Initialize" /> creates the window and the graphics context.</item>
///         <item><see cref="SetScene" /> provides the scene to render.</item>
///         <item><see cref="Run" /> enters the render loop and cleans up on exit.</item>
///     </list>
///     Not thread-safe. All members must be called from the main thread.
/// </remarks>
public sealed class GlfwApplication : IApplication
{
    private IRenderBackend _backend = null!;
    private SceneParameters _parameters = null!;
    private IScene? _scene;
    private GLFWwindowPtr _window;

    public bool Initialize(int width, int height, ReadOnlySpan<byte> title)
    {
        if (GLFW.Init() != GLFW.GLFW_TRUE)
            return false;

        _backend = RenderBackendFactory.Create();

        _window = GLFW.CreateWindow(width, height, title, null, null);
        if (_window.IsNull)
            return false;

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            WindowsThemeHelper.Watch(GLFW.GetWin32Window(_window));

        return _backend.InitializeContext(_window);
    }

    public unsafe bool Run()
    {
        if (_scene == null)
            return false;

        GLFW.SetFramebufferSizeCallback(_window, Resize);

        int width = 0, height = 0;
        GLFW.GetFramebufferSize(_window, ref width, ref height);
        Resize(_window, width, height);

        while (GLFW.WindowShouldClose(_window) != GLFW.GLFW_TRUE)
        {
            GLFW.PollEvents();
            RenderFrame();
        }

        return true;
    }

    public void SetScene(IScene scene) => _scene = scene;

    public unsafe void Dispose()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763) && !_window.IsNull)
            WindowsThemeHelper.UnWatch(GLFW.GetWin32Window(_window));

        _backend.Dispose();

        GLFW.SetFramebufferSizeCallback(_window, default(GLFWframebuffersizefun));
        GLFW.DestroyWindow(_window);
        GLFW.Terminate();
    }

    private unsafe void Resize(GLFWwindow* _, int width, int height)
    {
        if (width == 0 || height == 0)
            return;

        _parameters = new SceneParameters(width, height);
        _backend.Resize(width, height);
        RenderFrame();
    }

    private void RenderFrame()
    {
        using var builder = Impeller.DisplayListBuilderNew(new ImpellerRect
        {
            Width = _parameters.Width,
            Height = _parameters.Height
        });

        _scene!.Render(builder, _parameters);
        using var displayList = builder.CreateDisplayListNew();

        _backend.RenderFrame(displayList);
    }
}