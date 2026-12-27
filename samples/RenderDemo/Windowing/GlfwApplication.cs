using RenderDemo.Graphics;
using RenderDemo.Platform.Win32;
using RenderDemo.Scenes;
using Vertex.NET.GLFW;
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
    private SceneParameters _parameters;
    private IRenderBackend? _backend;
    private IScene? _scene;
    private WindowPtr _window;

    public bool Initialize(int width, int height, ReadOnlySpan<byte> title)
    {
        if (Glfw.Init() != Glfw.GLFW_TRUE)
            return false;

        _backend = RenderBackendFactory.Create();

        _window = Glfw.CreateWindow(width, height, title);
        if (_window.IsNull)
            return false;

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            WindowsThemeHelper.Watch(_window.GetWin32Window());

        return _backend.InitializeContext(_window);
    }

    public bool Run()
    {
        if (_scene == null)
            return false;

        _window.SetWindowRefreshCallback(RenderFrame);
        _window.SetFramebufferSizeCallback((w, h) =>
        {
            if (w <= 0 || h <= 0)
                return;

            lock (_renderLock)
            {
                _parameters = new SceneParameters(w, h);
                _backend?.Resize(w, h);
            }
        });

        var (width, height) = _window.GetFramebufferSize();
        lock (_renderLock)
        {
            _parameters = new SceneParameters(width, height);
            _backend?.Resize(width, height);
        }

        while (!_window.ShouldClose())
        {
            Glfw.PollEvents();
            RenderFrame();
        }

        return true;
    }

    public void SetScene(IScene scene) => _scene = scene;

    public void Dispose()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            WindowsThemeHelper.UnWatch(_window.GetWin32Window());

        _backend?.Dispose();
        _window.ClearCallbacks();
        _window.Destroy();
        Glfw.Terminate();
    }

    private readonly Lock _renderLock = new();
    private int _rendering;

    private void RenderFrame()
    {
        if (Interlocked.Exchange(ref _rendering, 1) != 0)
            return;

        try
        {
            lock (_renderLock)
            {
                if (_scene is null || _backend is null)
                    return;

                using var builder = Impeller.DisplayListBuilderNew(new ImpellerRect
                {
                    Width = _parameters.Width,
                    Height = _parameters.Height
                });

                _scene.Render(builder, _parameters);
                using var displayList = builder.CreateDisplayListNew();
                _backend.RenderFrame(displayList);
            }
        }
        finally
        {
            Volatile.Write(ref _rendering, 0);
        }
    }
}
