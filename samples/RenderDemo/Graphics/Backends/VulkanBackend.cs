using Hexa.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

public sealed class VulkanBackend : IRenderBackend
{
    private ImpellerContext _context;
    private nint _surfaceKhr;
    private ImpellerVulkanSwapchain _swapChain;

    public VulkanBackend() => GLFW.WindowHint(GLFW.GLFW_CLIENT_API, GLFW.GLFW_NO_API);

    public unsafe bool InitializeContext(GLFWwindowPtr window)
    {
        _context = Impeller.ContextCreateVulkanNew(
            Impeller.GetVersion(),
            new ImpellerContextVulkanSettings(null, &VulkanProcCallback));

        return !_context.IsNull && InitializeVulkanSurface(window);
    }

    public void Resize(int width, int height)
    {
        if (width <= 0 || height <= 0)
            return;

        if (!_swapChain.IsNull)
            _swapChain.Dispose();

        _swapChain = _context.VulkanSwapchainCreateNew(_surfaceKhr);
    }

    public void RenderFrame(ImpellerDisplayList displayList)
    {
        using var surface = _swapChain.AcquireNextSurfaceNew();
        if (surface.IsNull)
            return;

        surface.DrawDisplayList(displayList);
        surface.Present();
    }

    public void Dispose()
    {
        _swapChain.Dispose();
        _context.Dispose();
    }

    private unsafe bool InitializeVulkanSurface(GLFWwindowPtr window)
    {
        ImpellerContextVulkanInfo vkInfo = default;
        if (!_context.GetVulkanInfo(ref vkInfo))
            return false;

        if (GLFW.GetPhysicalDevicePresentationSupport(
                vkInfo.VkInstance,
                vkInfo.VkPhysicalDevice,
                vkInfo.GraphicsQueueFamilyIndex) != GLFW.GLFW_TRUE)
            return false;

        return GLFW.CreateWindowSurface(vkInfo.VkInstance, window, null, ref _surfaceKhr) == 0; // VK_SUCCESS == 0
    }

    private static unsafe void* VulkanProcCallback(void* vkInstance, byte* procName, void* _) =>
        GLFW.GetInstanceProcAddress(vkInstance, procName);
}