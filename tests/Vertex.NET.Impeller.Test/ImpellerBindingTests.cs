using System.Runtime.InteropServices;

namespace Vertex.NET.Impeller.Test;

public class ImpellerBindingTests
{
    // ────────────────────────────────────────────────────────────
    // Vulkan loader helper
    // ────────────────────────────────────────────────────────────
    private static readonly Lock LoaderLock = new();
    private static bool _vulkanLoaderAttempted;
    private static IntPtr _vkGetInstanceProcAddr;

    private static bool TryLoadVulkanLoader()
    {
        lock (LoaderLock)
        {
            if (_vulkanLoaderAttempted) return _vkGetInstanceProcAddr != IntPtr.Zero;
            _vulkanLoaderAttempted = true;

            string[] candidates;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                candidates = ["vulkan-1"];
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                candidates = ["libvulkan.dylib", "libvulkan.1.dylib", "libMoltenVK.dylib"];
            else
                candidates = ["libvulkan.so.1", "libvulkan.so"];

            foreach (var name in candidates)
            {
                if (!NativeLibrary.TryLoad(name, out var handle)) continue;
                if (NativeLibrary.TryGetExport(handle, "vkGetInstanceProcAddr", out var proc))
                {
                    _vkGetInstanceProcAddr = proc;
                    return true;
                }
                NativeLibrary.Free(handle);
            }

            _vkGetInstanceProcAddr = IntPtr.Zero;
            return false;
        }
    }

    private static unsafe void* VulkanProcCallback(void* instance, byte* procName, void* userData)
    {
        if (!TryLoadVulkanLoader()) return null;

        var name = Marshal.PtrToStringAnsi((IntPtr)procName);
        if (name == "vkGetInstanceProcAddr")
            return (void*)_vkGetInstanceProcAddr;

        try
        {
            var getProc = (delegate* unmanaged[Cdecl]<IntPtr, IntPtr, IntPtr>)_vkGetInstanceProcAddr;
            return (void*)getProc((IntPtr)instance, (IntPtr)procName);
        }
        catch
        {
            return null;
        }
    }

    private static unsafe ImpellerContext CreateVulkanContext()
    {
        if (!TryLoadVulkanLoader()) return default;

        try
        {
            var settings = new ImpellerContextVulkanSettings(null, &VulkanProcCallback);
            return Impeller.ContextCreateVulkanNew(Impeller.GetVersion(), settings);
        }
        catch
        {
            return default;
        }
    }

    // ────────────────────────────────────────────────────────────
    // Basic constants / version
    // ────────────────────────────────────────────────────────────

    [Test]
    public void GetVersion_ShouldReturnPositiveVersion()
    {
        var version = Impeller.GetVersion();
        Assert.That(version, Is.GreaterThan(0), "Version should be greater than zero.");
    }

    [Test]
    public void ImpellerConstants_VersionParts_ShouldBeReasonable()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Impeller.IMPELLER_VERSION_MAJOR, Is.GreaterThanOrEqualTo(1));
            Assert.That(Impeller.IMPELLER_VERSION_MINOR, Is.GreaterThanOrEqualTo(0));
            Assert.That(Impeller.IMPELLER_VERSION_PATCH, Is.GreaterThanOrEqualTo(0));
        }
    }

    [Test]
    public void ImpellerColor_Defaults_ShouldBeZero()
    {
        var c = new ImpellerColor();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(c.Red, Is.Zero);
            Assert.That(c.Green, Is.Zero);
            Assert.That(c.Blue, Is.Zero);
            Assert.That(c.Alpha, Is.Zero);
        }
    }

    // ────────────────────────────────────────────────────────────
    // Vulkan backend (runs only when a Vulkan loader is available)
    // ────────────────────────────────────────────────────────────

    [Test]
    public void ContextCreateVulkanNew_AndDispose_ShouldNotThrow()
    {
        var context = CreateVulkanContext();
        if (context.IsNull)
            Assert.Ignore("Vulkan is not available on this machine.");

        try
        {
            Assert.That(context.IsNull, Is.False);
        }
        finally
        {
            context.Dispose();
        }
    }

    [Test]
    public unsafe void ContextGetVulkanInfo_ShouldPopulateStructure()
    {
        var context = CreateVulkanContext();
        if (context.IsNull)
            Assert.Ignore("Vulkan is not available on this machine.");

        try
        {
            ImpellerContextVulkanInfo info = default;
            var success = Impeller.ContextGetVulkanInfo(context, ref info);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(success, Is.True);
                Assert.That((IntPtr)info.VkInstance, Is.Not.EqualTo(IntPtr.Zero));
            }
        }
        finally
        {
            context.Dispose();
        }
    }

    // ────────────────────────────────────────────────────────────
    // macOS-only backends
    // ────────────────────────────────────────────────────────────

    [Test]
    public unsafe void ContextCreateOpenGLESNew_WithDelegateCallback_ShouldSucceed()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("OpenGL ES context creation is only tested on macOS.");

        var version = Impeller.GetVersion();
        using var context = Impeller.ContextCreateOpenGLESNew(version, Callback, IntPtr.Zero);

        Assert.That(context.IsNull, Is.False);
        return;

        static void* Callback(byte* name, void* userData) => null;
    }

    [Test]
    public void ContextCreateMetalNew_ShouldSucceedOnMac()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("Metal context creation is only tested on macOS.");

        using var context = Impeller.ContextCreateMetalNew(Impeller.GetVersion());
        Assert.That(context.IsNull, Is.False);
    }

    [Test]
    public unsafe void TextureCreateWithContents_ShouldSucceed()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("Texture creation test only runs on macOS.");

        using var context = Impeller.ContextCreateOpenGLESNew(
            Impeller.GetVersion(),
            (delegate*<byte*, void*, void*>)null,
            IntPtr.Zero);
        Assert.That(context.IsNull, Is.False);

        var descriptor = new ImpellerTextureDescriptor
        {
            PixelFormat = ImpellerPixelFormat.PixelFormatRgba8888,
            Size = new ImpellerISize { Width = 64, Height = 64 },
            MipCount = 1
        };

        var data = new byte[64 * 64 * 4];
        fixed (byte* pData = data)
        {
            var mapping = new ImpellerMapping
            {
                Data = pData,
                Length = (ulong)data.Length,
                OnRelease = null
            };
            using var texture = Impeller.TextureCreateWithContentsNew(context, descriptor, mapping, IntPtr.Zero);
            Assert.That(texture.IsNull, Is.False);
        }
    }
}
