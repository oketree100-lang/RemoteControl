using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace RemoteCore;

public struct WinStructs
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct WNDCLASSEX
    {
        public uint cbSize;
        public uint style;
        public WindowsApi.WndProcDelegate lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        public string? lpszMenuName;
        public string lpszClassName;
        public IntPtr hIconSm;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public POINT pt;
    }
}

public enum WinConst
{
    
}

public class WindowsApi
{
    private WndProcDelegate? _wndProc;
    private IntPtr _handle;
    private const string ClassName = "RemoteCoreWindow";

    private const string User32 = "user32.dll";
    private const string Kernel32 = "kernel32.dll";

    [DllImport(Kernel32, CharSet = CharSet.Unicode)]
    public static extern IntPtr GetModuleHandleW(string? lpModuleName);

    [DllImport(User32, CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern ushort RegisterClassExW(ref WinStructs.WNDCLASSEX lpwcx);

    [DllImport(User32, CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr CreateWindowExW(
        uint dwExStyle,
        string lpClassName,
        string lpWindowName,
        uint dwStyle,
        int x,
        int y,
        int nWidth,
        int nHeight,
        IntPtr hWndParent,
        IntPtr hMenu,
        IntPtr hInstance,
        IntPtr lpParam
    );

    [DllImport(User32)]
    public static extern IntPtr DefWindowProcW(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );

    [DllImport(User32)]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport(User32)]
    public static extern bool DestroyWindow(IntPtr hWnd);

    [DllImport(User32)]
    internal static extern sbyte GetMessageW(
        out WinStructs.MSG lpMsg,
        IntPtr hWnd,
        uint wMsgFilterMin,
        uint wMsgFilterMax
    );

    [DllImport(User32)]
    internal static extern bool TranslateMessage(ref WinStructs.MSG lpMsg);

    [DllImport(User32)]
    internal static extern IntPtr DispatchMessageW(ref WinStructs.MSG lpMsg);

    [DllImport(User32)]
    public static extern void PostQuitMessage(int nExitCode);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate IntPtr WndProcDelegate(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );

    public void CreateWindow(string title, int width, int height)
    {
        IntPtr instance = GetModuleHandleW(null);

        _wndProc = (hwnd, msg, wParam, lParam) =>
        {
            switch (msg)
            {
                case 0x0010:
                    DestroyWindow(hwnd);
                    return IntPtr.Zero;
                case 0x0002:
                    PostQuitMessage(0);
                    return IntPtr.Zero;
                case 0x0005:
                    int width = (int)(lParam.ToInt64() & 0xFFFF);
                    int height = (int)((lParam.ToInt64() >> 16) & 0xFFFF);
                    break;
            }

            return DefWindowProcW(hwnd, msg, wParam, lParam);
        };

        WinStructs.WNDCLASSEX wc = new()
        {
            cbSize = (uint)Marshal.SizeOf<WinStructs.WNDCLASSEX>(),
            style = 0x0003,
            lpfnWndProc = _wndProc,
            cbClsExtra = 0,
            cbWndExtra = 0,
            hInstance = instance,
            hIcon = IntPtr.Zero,
            hCursor = IntPtr.Zero,
            hbrBackground = IntPtr.Zero,
            lpszMenuName = null,
            lpszClassName = ClassName,
            hIconSm = IntPtr.Zero
        };

        ushort atom = RegisterClassExW(ref wc);

        if (atom == 0)
        {
            throw new InvalidOperationException($"Failed to register window class. Error: {Marshal.GetLastWin32Error()}");
        }

        IntPtr handle = CreateWindowExW(
            0,
            ClassName,
            title,
            0x00CF0000,
            int.MinValue,
            int.MinValue,
            width,
            height,
            IntPtr.Zero,
            IntPtr.Zero,
            instance,
            IntPtr.Zero
        );

        if (handle == IntPtr.Zero)
        {
            throw new InvalidOperationException("Failed to create a window");
        }

        ShowWindow(handle, 5);

        _handle = handle;
    }

    public void DoEvents()
    {
        sbyte result = GetMessageW(
            out WinStructs.MSG msg,
            _handle,
            0,
            0
        );

        TranslateMessage(ref msg);
        DispatchMessageW(ref msg);
    }

    public static WindowClass CreateWindowClass(string title, int width, int height)
    {
        WindowsApi api = new WindowsApi();
        api.CreateWindow(title, width, height);

        return new WindowClass{
            Api = api,
            DoEvents = api.DoEvents
        };
    }
}