using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class ClickThroughInterop
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    public static void SetClickThrough(IntPtr handle, bool enabled)
    {
        if (handle == IntPtr.Zero)
            return;

        var style = GetWindowLong(handle, NativeWindowStyles.GwlExStyle);
        var updated = enabled
            ? style | NativeWindowStyles.WsExTransparent
            : style & ~NativeWindowStyles.WsExTransparent;

        if (updated != style)
            SetWindowLong(handle, NativeWindowStyles.GwlExStyle, updated);
    }

    public static void MarkAsToolWindow(IntPtr handle)
    {
        if (handle == IntPtr.Zero)
            return;

        var style = GetWindowLong(handle, NativeWindowStyles.GwlExStyle);
        SetWindowLong(handle, NativeWindowStyles.GwlExStyle, style | NativeWindowStyles.WsExToolWindow);
    }
}
