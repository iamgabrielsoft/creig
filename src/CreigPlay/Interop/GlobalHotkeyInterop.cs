using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class GlobalHotkeyInterop
{
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public static bool Register(IntPtr handle, int id, uint modifiers, uint virtualKey) =>
        handle != IntPtr.Zero && RegisterHotKey(handle, id, modifiers, virtualKey);

    public static bool Unregister(IntPtr handle, int id) =>
        handle != IntPtr.Zero && UnregisterHotKey(handle, id);
}
