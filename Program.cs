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
            });

        // 1. Fix White Screen: Robust Loading Logic
        // Try to load from local file system first (Debug mode)
        string localIndex = Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
        // If not found, use Embedded Resource (Single File Release)
        if (!File.Exists(localIndex))
        {
            _window.RegisterCustomSchemeHandler("app", (object sender, string scheme, string url, out string contentType) =>
            {
                contentType = "text/plain";
                var path = new Uri(url).AbsolutePath.TrimStart('/');
                if (string.IsNullOrEmpty(path)) path = "index.html";

                var resourcePath = $"LoLHelperCS.frontend.dist.{path.Replace('/', '.')}";
                var assembly = typeof(Program).Assembly;
                var stream = assembly.GetManifestResourceStream(resourcePath);

                if (stream == null) return null;

                if (path.EndsWith(".html")) contentType = "text/html";
                else if (path.EndsWith(".js")) contentType = "text/javascript";
                else if (path.EndsWith(".css")) contentType = "text/css";
                else if (path.EndsWith(".svg")) contentType = "image/svg+xml";

                return stream;
            });
            _window.Load("app://local/index.html");
        }
        else
        {
            _window.Load(localIndex);
        }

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
                var summonersJson = await _connector.GetSummonerAsync();
                // We send raw JSON string as data property
                // Note: GetSummonerAsync returns a JSON string, so we need to avoid double serialization for the data part if possible
                // or just let JS parse it twice.
                // Let's assume GetSummonerAsync returns a specific object structure in real implementation.
                // In mock, it returns json string. 
                // Let's deserialise it to object before sending so current serialization works cleanly
                var dataObj = JsonSerializer.Deserialize<object>(summonersJson);
                window?.SendWebMessage(JsonSerializer.Serialize(new { type = "summoners_data", data = dataObj }));
            }
        }
    }

    private static void HotkeyLoop()
    {
        // 2. Fix Hotkey: "Hold to Show" behavior (Polling)
        // Detect Alt (0x12) + Space (0x20)
        // You can change keys here.
        
        bool isVisible = false;

        while (!_cts.IsCancellationRequested)
        {
            // Check if Alt and Space are currently pressed
            // GetAsyncKeyState returns short, highest bit set means key is down
            bool altDown = (NativeMethods.GetAsyncKeyState(0x12) & 0x8000) != 0; 
            bool spaceDown = (NativeMethods.GetAsyncKeyState(0x20) & 0x8000) != 0;

            bool shouldShow = altDown && spaceDown;

            if (shouldShow && !isVisible)
            {
                // Show Window
                 if (_window != null)
                {
                    NativeMethods.ShowWindow(_window.WindowHandle, NativeMethods.SW_SHOWNORMAL);
                    NativeMethods.SetForegroundWindow(_window.WindowHandle);
                    isVisible = true;
                }
            }
            else if (!shouldShow && isVisible)
            {
                // Hide Window (Minimize or Hide)
                // NativeMethods.ShowWindow(_window.WindowHandle, NativeMethods.SW_HIDE); // Completely hide
                // Or user might just want to minimize? User said "Show to front... then go back".
                // Usually "Hide" is cleaner for an overlay tool.
                if (_window != null)
                {
                    NativeMethods.ShowWindow(_window.WindowHandle, NativeMethods.SW_HIDE);
                    isVisible = false;
                }
            }

            Thread.Sleep(50); // Poll every 50ms
        }
    }
}
