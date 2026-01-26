using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading;
using Photino.NET;
// using PhotinoNET;

namespace LoLHelperCS;

class Program
{
    private static PhotinoWindow? _window;
    private static LcuConnector _connector = new();
    private static CancellationTokenSource _cts = new();

    [STAThread]
    static void Main(string[] args)
    {
        // Start Hotkey Thread (Windows Only)
        if (OperatingSystem.IsWindows())
        {
            var hotkeyThread = new Thread(HotkeyLoop);
            hotkeyThread.SetApartmentState(ApartmentState.STA);
            hotkeyThread.IsBackground = true;
            hotkeyThread.Start();
        }

        _window = new PhotinoWindow()
            .SetTitle("LoL Helper Demo")
            .SetUseOsDefaultSize(false)
            .SetSize(new Size(800, 600))
            .Center()
            .RegisterWebMessageReceivedHandler((object? sender, string message) =>
            {
                var window = sender as PhotinoWindow;
                HandleWebMessage(window, message);
            })
            .Load("wwwroot/index.html"); 

        // Inject resource handler for embedded files (Optional for SingleFile)
        // For this demo, we assume the build copies the dist files or we load from file system
        // To make it truly single file, we would use _window.RegisterCustomSchemeHandler.
        // But for simplicity in this step, we rely on the file system or default behavior.

        _window.WaitForClose();
        _cts.Cancel();
    }

    private static async void HandleWebMessage(PhotinoWindow? window, string message)
    {
        if (message == "connect")
        {
            bool success = await _connector.ConnectAsync();
            window?.SendWebMessage(JsonSerializer.Serialize(new { type = "status", connected = success }));
            
            if (success)
            {
                var summoner = await _connector.GetSummonerAsync();
                window?.SendWebMessage(JsonSerializer.Serialize(new { type = "summoner", data = summoner }));
            }
        }
    }

    private static void HotkeyLoop()
    {
        // Register Alt+Space (MOD_ALT=1, VK_SPACE=0x20)
        // HWND=IntPtr.Zero means thread message, but requires message loop.
        if (!NativeMethods.RegisterHotKey(IntPtr.Zero, 1, NativeMethods.MOD_ALT, NativeMethods.VK_SPACE))
        {
             // Log error
        }

        NativeMethods.MSG msg;
        while (NativeMethods.GetMessage(out msg, IntPtr.Zero, 0, 0) && !_cts.IsCancellationRequested)
        {
            if (msg.message == NativeMethods.WM_HOTKEY)
            {
                // Bring window to front
                if (_window != null)
                {
                    NativeMethods.ShowWindow(_window.WindowHandle, NativeMethods.SW_RESTORE);
                    NativeMethods.SetForegroundWindow(_window.WindowHandle);
                }
            }
            NativeMethods.TranslateMessage(ref msg);
            NativeMethods.DispatchMessage(ref msg);
        }
        
        NativeMethods.UnregisterHotKey(IntPtr.Zero, 1);
    }
}
