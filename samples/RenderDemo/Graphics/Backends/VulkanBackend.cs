using Vertex.NET.GLFW;
using Vertex.NET.Impeller;

namespace RenderDemo.Graphics.Backends;

public sealed class VulkanBackend : IRenderBackend
{
    private nint _surfaceKhr;
    private ImpellerContext _context;
    private ImpellerVulkanSwapchain _swapChain;

    public VulkanBackend() => Glfw.WindowHint(GlfwWindowHintEnum.GlfwClientApi, GlfwClientApi.GlfwNoApi);

    public unsafe bool InitializeContext(WindowPtr window)
    {
        _context = Impeller.ContextCreateVulkanNew(Impeller.GetVersion(), new ImpellerContextVulkanSettings(null, &VulkanProcCallback));

        return !_context.IsNull && InitializeVulkanSurface(window);
    }

    public void Resize(int width, int height)
    {
        if (!_swapChain.IsNull)
            _swapChain.Dispose();

        _swapChain = _context.VulkanSwapchainCreateNew(_surfaceKhr);
    }

    public void RenderFrame(ImpellerDisplayList displayList)
    {
        using var surface = _swapChain.AcquireNextSurfaceNew();
        if (surface.IsNull) return;

        surface.DrawDisplayList(displayList);
        surface.Present();
    }

    public void Dispose()
    {
        _swapChain.Dispose();
        _context.Dispose();
    }

    private unsafe bool InitializeVulkanSurface(WindowPtr window)
    {
        if (!_context.TryGetVulkanInfo(out var vkInfo))
            return false;

        return Glfw.GetPhysicalDevicePresentationSupport(
            vkInfo.VkInstance,
            vkInfo.VkPhysicalDevice,
            vkInfo.GraphicsQueueFamilyIndex) == Glfw.GLFW_TRUE &&
               window.TryCreateWindowSurface(vkInfo.VkInstance, out _surfaceKhr);
    }

    private static unsafe void* VulkanProcCallback(void* vkInstance, byte* procName, void* _) =>
        Glfw.GetInstanceProcAddress(vkInstance, procName);
}
