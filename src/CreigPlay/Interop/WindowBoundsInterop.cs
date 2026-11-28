using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class WindowBoundsInterop
{
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr hWnd, out Win32Rect lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool MoveWindow(IntPtr hWnd, int x, int y, int nWidth, int nHeight, bool bRepaint);

    public static bool TryGetBounds(IntPtr handle, out Win32Rect rect)
    {
        if (handle == IntPtr.Zero)
        {
            rect = default;
            return false;
        }

        return GetWindowRect(handle, out rect);
    }

    public static bool TryMove(IntPtr handle, int left, int top, int width, int height)
    {
        if (handle == IntPtr.Zero || width <= 0 || height <= 0)
            return false;

        return MoveWindow(handle, left, top, width, height, true);
    }
}
