using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class DwmBackdropInterop
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwcpRound = 2;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    public static void TryEnableDarkFrame(IntPtr handle)
    {
        if (handle == IntPtr.Zero)
            return;

        var enabled = 1;
        _ = DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkMode, ref enabled, sizeof(int));
    }

    public static void TryEnableRoundedCorners(IntPtr handle)
    {
        if (handle == IntPtr.Zero)
            return;

        var preference = DwmwcpRound;
        _ = DwmSetWindowAttribute(handle, DwmwaWindowCornerPreference, ref preference, sizeof(int));
    }
}
