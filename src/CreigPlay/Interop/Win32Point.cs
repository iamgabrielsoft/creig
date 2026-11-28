using System.Runtime.InteropServices;

namespace CreigPlay.Interop;

[StructLayout(LayoutKind.Sequential)]
public struct Win32Point
{
    public int X;
    public int Y;
}
