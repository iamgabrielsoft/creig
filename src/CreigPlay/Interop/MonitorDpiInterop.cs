using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class MonitorDpiInterop
{
    private const uint StandardDpi = 96;

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    public static double GetScaleFactor(IntPtr handle)
    {
        if (handle == IntPtr.Zero)
            return 1.0;

        var dpi = GetDpiForWindow(handle);
        return dpi == 0 ? 1.0 : dpi / (double)StandardDpi;
    }
}
