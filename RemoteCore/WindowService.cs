using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace RemoteCore;

public sealed class WindowClass
{
    public required object Api { get; init; }
    public required Action DoEvents { get; init; }
}

public class WindowService
{
    private static string _os = GetOs();

    private static string GetOs()
    {
        if (OperatingSystem.IsWindows())
        {
            return "windows";
        }
        else if (OperatingSystem.IsLinux())
        {
            return "linux";
        }
        else if (OperatingSystem.IsMacOS())
        {
            return "macos";
        }
        
        throw new PlatformNotSupportedException($"Window creation is not supported on {RuntimeInformation.OSDescription}");
    }

    public static WindowClass CreateWindow(string title, int width, int height)
    {
        return GetOs() switch
        {
            "windows" => WindowsApi.CreateWindowClass(title, width, height),
            _ => throw new InvalidOperationException("Could not produce a window.")
        };
    }
}