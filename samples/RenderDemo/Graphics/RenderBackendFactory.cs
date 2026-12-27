using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using RenderDemo.Graphics.Backends;
using SharpMetal.Metal;
using Vertex.NET.GLFW;

namespace RenderDemo.Graphics;

public static class RenderBackendFactory
{
    public static IRenderBackend Create()
    {
        if (OperatingSystem.IsMacOS() && TryCreateMacBackend() is { } metalBackend)
            return metalBackend;

        if (Glfw.VulkanSupported() == Glfw.GLFW_TRUE)
            return new VulkanBackend();

        return new OpenGlBackend();
    }

    [SupportedOSPlatform("macos")]
    private static MetalBackend? TryCreateMacBackend()
    {
        var device = MTLDevice.CreateSystemDefaultDevice();
        if (device.NativePtr == IntPtr.Zero)
            return new MetalBackend(device);

        InitMacVulkanLoader();
        return null;
    }

    [SupportedOSPlatform("macos")]
    private static void InitMacVulkanLoader()
    {
        foreach (var candidate in (ReadOnlySpan<string>)
                 ["/opt/homebrew/lib/libvulkan.1.dylib", "/usr/local/lib/libvulkan.1.dylib"])
        {
            if (!File.Exists(candidate))
                continue;

            var loader = NativeLibrary.Load(candidate);
            var getInstanceProcAddr = NativeLibrary.GetExport(loader, "vkGetInstanceProcAddr");
            Glfw.InitVulkanLoader(getInstanceProcAddr);
            return;
        }
    }
}
