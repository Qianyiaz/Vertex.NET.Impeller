using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Hexa.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Core;

/// <summary>
///     GLFW-backed implementation of <see cref="IApplication" /> that renders using
///     Impeller via either the Vulkan or the OpenGL ES backend.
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
    private ImpellerContext _context;
    private bool _isVulkanSupported;
    private SceneParameters _parameters = null!;
    private IScene? _scene;
    private ImpellerSurface _surface;
    private ImpellerVulkanSwapchain _swapChain;
    private GLFWwindowPtr _window;
    private nint _surfaceKhr;

    public unsafe bool Initialize(int width, int height, ReadOnlySpan<byte> title)
    {
        if (GLFW.Init() != GLFW.GLFW_TRUE)
            return false;

        if (OperatingSystem.IsMacOS())
            InitMacVulkanLoader();

        _isVulkanSupported = GLFW.VulkanSupported() == GLFW.GLFW_TRUE;

        if (_isVulkanSupported)
        {
            GLFW.WindowHint(GLFW.GLFW_CLIENT_API, GLFW.GLFW_NO_API);
        }
        else
        {
            GLFW.WindowHint(GLFW.GLFW_CONTEXT_VERSION_MAJOR, 3);
            GLFW.WindowHint(GLFW.GLFW_CONTEXT_VERSION_MINOR, 1);
            GLFW.WindowHint(GLFW.GLFW_CLIENT_API, GLFW.GLFW_OPENGL_ES_API);
        }

        _window = GLFW.CreateWindow(width, height, title, null, null);
        if (_window.IsNull)
        {
            GLFW.Terminate();
            return false;
        }

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            WindowsThemeHelper.SystemThemeWatcher.Watch(GLFW.GetWin32Window(_window));

        if (!_isVulkanSupported)
        {
            GLFW.MakeContextCurrent(_window);
            GLFW.SwapInterval(1); // V-sync On
        }

        _context = _isVulkanSupported
            ? Impeller.ContextCreateVulkanNew(
                Impeller.GetVersion(),
                new ImpellerContextVulkanSettings(null, &VulkanProcCallback))
            : Impeller.ContextCreateOpenGLESNew(
                Impeller.GetVersion(),
                GlProcAddressCallback,
                null);

        if (_context.IsNull)
            return false;

        return !_isVulkanSupported || InitializeVulkanBackend();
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

    private unsafe void Resize(GLFWwindow* _, int width, int height)
    {
        if (width == 0 || height == 0)
            return;

        _parameters = new SceneParameters(width, height);

        if (_isVulkanSupported)
        {
            if (!_swapChain.IsNull) _swapChain.Dispose();

            _swapChain = _context.VulkanSwapchainCreateNew(_surfaceKhr);
        }
        else
        {
            if (!_surface.IsNull) _surface.Dispose();

            _surface = _context.SurfaceCreateWrappedFboNew(
                0u,
                ImpellerPixelFormat.PixelFormatRgba8888,
                new ImpellerISize { Width = width, Height = height });
        }

        RenderFrame();
    }

    public unsafe void Dispose()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763) && !_window.IsNull)
            WindowsThemeHelper.SystemThemeWatcher.UnWatch(GLFW.GetWin32Window(_window));

        if (!_surface.IsNull)
            _surface.Dispose();

        if (!_swapChain.IsNull)
            _swapChain.Dispose();

        if (!_isVulkanSupported)
            GLFW.MakeContextCurrent(default);

        GLFW.SetFramebufferSizeCallback(_window, default(GLFWframebuffersizefun));
        GLFW.DestroyWindow(_window);

        if (!_context.IsNull)
            _context.Dispose();

        GLFW.Terminate();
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

        if (_isVulkanSupported)
        {
            if (_swapChain.IsNull)
                return;

            using var surface = _swapChain.AcquireNextSurfaceNew();
            if (surface.IsNull)
                return;

            surface.DrawDisplayList(displayList);
            surface.Present();
        }
        else
        {
            if (_surface.IsNull)
                return;

            _surface.DrawDisplayList(displayList);
            GLFW.SwapBuffers(_window);
        }
    }

    private unsafe bool InitializeVulkanBackend()
    {
        ImpellerContextVulkanInfo vkInfo = default;
        if (!_context.GetVulkanInfo(ref vkInfo))
            return false;

        if (GLFW.GetPhysicalDevicePresentationSupport(
                vkInfo.VkInstance,
                vkInfo.VkPhysicalDevice,
                vkInfo.GraphicsQueueFamilyIndex) != GLFW.GLFW_TRUE) return false;
        return GLFW.CreateWindowSurface(vkInfo.VkInstance, _window, null, ref _surfaceKhr) == 0; // VK_SUCCESS == 0
    }

    [SupportedOSPlatform("macos")]
    private static void InitMacVulkanLoader()
    {
        // GLFW only dlopens libvulkan from the default search path, which excludes Homebrew's /opt/homebrew/lib.
        foreach (var candidate in (ReadOnlySpan<string>)["/opt/homebrew/lib/libvulkan.1.dylib", "/usr/local/lib/libvulkan.1.dylib"])
        {
            if (!File.Exists(candidate))
                continue;

            var loader = NativeLibrary.Load(candidate);
            var getInstanceProcAddr = NativeLibrary.GetExport(loader, "vkGetInstanceProcAddr");
            GLFW.InitVulkanLoader(getInstanceProcAddr);
            return;
        }
    }

    private static unsafe void* GlProcAddressCallback(byte* procName, void* _) =>
        GLFW.GetProcAddress(procName);

    private static unsafe void* VulkanProcCallback(void* vkInstance, byte* procName, void* _) =>
        GLFW.GetInstanceProcAddress(vkInstance, procName);
}
