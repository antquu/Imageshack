// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Runtime.InteropServices;

namespace ImageShackAdmin;

// Windows calls used to rebuild the Windows 7 Aero frame on Windows 10 and 11
internal static class Natif
{
    // ---------- Blur behind the window ----------
    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public int AccentState;
        public int AccentFlags;
        public uint GradientColor;
        public int AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CompositionData
    {
        public int Attribute;
        public IntPtr Data;
        public int Size;
    }

    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref CompositionData data);

    private const int WCA_ACCENT_POLICY = 19;
    private const int ACCENT_ENABLE_BLURBEHIND = 3;

    // Gaussian blur of whatever is behind the window. Vista and 7 did this with
    // DwmEnableBlurBehindWindow, which only makes windows transparent since Windows 8.
    public static bool Flou(IntPtr hwnd)
    {
        var accent = new AccentPolicy { AccentState = ACCENT_ENABLE_BLURBEHIND };
        int taille = Marshal.SizeOf(accent);
        IntPtr ptr = Marshal.AllocHGlobal(taille);
        try
        {
            Marshal.StructureToPtr(accent, ptr, false);
            var data = new CompositionData { Attribute = WCA_ACCENT_POLICY, Data = ptr, Size = taille };
            return SetWindowCompositionAttribute(hwnd, ref data) != 0;
        }
        finally { Marshal.FreeHGlobal(ptr); }
    }

    // ---------- Maximized size ----------
    // A borderless window would cover the taskbar when maximized: WM_GETMINMAXINFO
    // gives it the work area of its monitor instead.
    public const int WM_GETMINMAXINFO = 0x0024;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MINMAXINFO
    {
        public POINT Reserved, MaxSize, MaxPosition, MinTrackSize, MaxTrackSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int Size;
        public RECT Monitor, Travail;
        public int Flags;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, int flags);

    [DllImport("user32.dll")]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MONITORINFO info);

    public static void TailleMaximisee(IntPtr hwnd, IntPtr lParam)
    {
        IntPtr ecran = MonitorFromWindow(hwnd, 2 /* MONITOR_DEFAULTTONEAREST */);
        if (ecran == IntPtr.Zero) return;
        var info = new MONITORINFO { Size = Marshal.SizeOf<MONITORINFO>() };
        if (!GetMonitorInfo(ecran, ref info)) return;
        var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);
        mmi.MaxPosition.X = info.Travail.Left - info.Monitor.Left;
        mmi.MaxPosition.Y = info.Travail.Top - info.Monitor.Top;
        mmi.MaxSize.X = info.Travail.Right - info.Travail.Left;
        mmi.MaxSize.Y = info.Travail.Bottom - info.Travail.Top;
        Marshal.StructureToPtr(mmi, lParam, true);
    }
}


// Window attributes of the Windows 11 Desktop Window Manager
internal static class Dwm
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    public const int DWMWA_BORDER_COLOR = 34;

    public static int Definir(IntPtr hwnd, int attr, int valeur) => DwmSetWindowAttribute(hwnd, attr, ref valeur, 4);
}
