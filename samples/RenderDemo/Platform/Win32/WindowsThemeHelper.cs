using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace RenderDemo.Platform.Win32;

/// <summary>
///     Helper for enabling dark-mode title bars on Windows.
///     Uses the DWM ImmersiveDarkMode attribute plus undocumented UxTheme exports,
///     and subclasses the window to auto-resync when the system theme changes.
/// </summary>
/// <remarks>
///     Requires Windows 10 1809 (10.0.17763) or later. On earlier builds the
///     undocumented UxTheme ordinals do not exist and invoking them crashes the process.
/// </remarks>
[SupportedOSPlatform("windows10.0.17763")]
public static unsafe partial class WindowsThemeHelper
{
    private const string DwmApi = "dwmapi.dll";
    private const string ComCtl32 = "comctl32.dll";
    private const string User32 = "user32.dll";
    private const string UxTheme = "uxtheme.dll";

    private const uint MsgActivate = 0x0086;
    private const uint MsgSettingChange = 0x001A;
    private const nuint SubclassId = 0x1001;

    private static readonly int DwmUseImmersiveDarkMode =
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041) ? 20 : 19;

    private static readonly nint SubclassProcPtr =
        (nint)(delegate* unmanaged[Stdcall]<nint, uint, nint, nint, nuint, nint, nint>)&OnSubclass;

    static WindowsThemeHelper() => SetPreferredAppMode(1); // Allow Dark

    public static void Watch(nint hwnd)
    {
        if (hwnd == 0) throw new ArgumentException("Invalid window handle", nameof(hwnd));
        SyncWindowThemeMode(hwnd, GetSystemIsUseDarkMode());
        SetWindowSubclass(hwnd, SubclassProcPtr, SubclassId, 0);
    }

    public static void UnWatch(nint hwnd) =>
        RemoveWindowSubclass(hwnd, SubclassProcPtr, SubclassId);

    private static void SyncWindowThemeMode(nint hwnd, bool isDark)
    {
        AllowDarkModeForWindow(hwnd, isDark);
        DwmSetWindowAttribute(hwnd, DwmUseImmersiveDarkMode, ref isDark, sizeof(int));
        FlushMenuThemes();
        DefWindowProcW(hwnd, MsgActivate, 0, 0);
        DefWindowProcW(hwnd, MsgActivate, 1, 0);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint OnSubclass(nint hwnd, uint msg, nint wParam, nint lParam, nuint uIdSubclass, nint dwRefData)
    {
        if (msg == MsgSettingChange && Marshal.PtrToStringUni(lParam) == "ImmersiveColorSet")
            SyncWindowThemeMode(hwnd, GetSystemIsUseDarkMode());

        return DefSubclassProc(hwnd, msg, wParam, lParam);
    }

    #region Imports

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(DwmApi)]
    private static partial void DwmSetWindowAttribute(nint hwnd, int attr,
        [MarshalAs(UnmanagedType.Bool)] ref bool attrValue, int attrSize);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(User32)]
    private static partial void DefWindowProcW(nint hwnd, uint msg, nint wParam, nint lParam);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(UxTheme, EntryPoint = "#133")]
    private static partial void AllowDarkModeForWindow(nint hwnd, [MarshalAs(UnmanagedType.Bool)] bool allow);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(UxTheme, EntryPoint = "#135")]
    private static partial void SetPreferredAppMode(int appMode);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(UxTheme, EntryPoint = "#136")]
    private static partial void FlushMenuThemes();

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [return: MarshalAs(UnmanagedType.Bool)]
    [LibraryImport(UxTheme, EntryPoint = "#138")]
    private static partial bool GetSystemIsUseDarkMode();

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(ComCtl32)]
    private static partial void SetWindowSubclass(nint hwnd, nint pfnSubclass, nuint uIdSubclass, nint dwRefData);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(ComCtl32)]
    private static partial void RemoveWindowSubclass(nint hwnd, nint pfnSubclass, nuint uIdSubclass);

    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport(ComCtl32)]
    private static partial nint DefSubclassProc(nint hwnd, uint uMsg, nint wParam, nint lParam);

    #endregion
}