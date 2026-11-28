using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

public static class TrayIconInterop
{
    private const uint NimAdd = 0x00000000;
    private const uint NimModify = 0x00000001;
    private const uint NimDelete = 0x00000002;
    private const uint NifMessage = 0x00000001;
    private const uint NifTip = 0x00000004;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NotifyIconData
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uID;
        public uint uFlags;
        public uint uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool Shell_NotifyIcon(uint dwMessage, ref NotifyIconData lpData);

    public static bool AddOrUpdate(IntPtr handle, uint iconId, uint callbackMessage, string tooltip, bool isUpdate)
    {
        if (handle == IntPtr.Zero)
            return false;

        var data = new NotifyIconData
        {
            cbSize = (uint)Marshal.SizeOf<NotifyIconData>(),
            hWnd = handle,
            uID = iconId,
            uFlags = NifMessage | NifTip,
            uCallbackMessage = callbackMessage,
            szTip = tooltip.Length > 127 ? tooltip[..127] : tooltip
        };

        return Shell_NotifyIcon(isUpdate ? NimModify : NimAdd, ref data);
    }

    public static bool Remove(IntPtr handle, uint iconId)
    {
        if (handle == IntPtr.Zero)
            return false;

        var data = new NotifyIconData
        {
            cbSize = (uint)Marshal.SizeOf<NotifyIconData>(),
            hWnd = handle,
            uID = iconId
        };

        return Shell_NotifyIcon(NimDelete, ref data);
    }
}
