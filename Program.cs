using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Photino.NET;
using LoLHelperCS.Lcu;
using LoLHelperCS.Settings;

namespace LoLHelperCS;

class Program
{
    private static PhotinoWindow? _window;
    private static LcuConnector _connector = new();
    private static CancellationTokenSource _cts = new();
    private static System.Timers.Timer? _pollingTimer;

    [STAThread]
    static void Main(string[] args)
    {
        
        // DEBUG: Logging to file to diagnose startup issues
        try 
        {
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");
            File.WriteAllText(logPath, $"Startup Log: {DateTime.Now}\n");
            
            // Log embedded resources
            var assembly = typeof(Program).Assembly;
            var resources = assembly.GetManifestResourceNames();
            File.AppendAllText(logPath, $"Detected {resources.Length} Embedded Resources:\n");
            foreach (var res in resources)
            {
                File.AppendAllText(logPath, $" - {res}\n");
            }
        }
        catch { /* Ignore logging errors */ }

        AppDomain.CurrentDomain.UnhandledException += (s, e) => {
            try {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");
                File.AppendAllText(logPath, $"\n[CRITICAL ERROR] {(e.ExceptionObject as Exception)?.ToString()}\n");
            } catch { }
        };

        // Start Hotkey Thread (Windows Only)
        if (OperatingSystem.IsWindows())
        {
            var hotkeyThread = new Thread(HotkeyLoop);
            hotkeyThread.IsBackground = true;
            hotkeyThread.Start();
        }

        // Load Frontend - determine path first
        string localIndex = Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
        
        // Log path check
        try {
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");
            File.AppendAllText(logPath, $"Checking local index: {localIndex} (Exists: {File.Exists(localIndex)})\n");
        } catch { }

        bool useEmbeddedResources = !File.Exists(localIndex);

        _window = new PhotinoWindow()
            .SetTitle("LoL Helper - Game Info")
            .SetUseOsDefaultSize(false)
            .SetSize(new Size(2200, 1400))
            .Center()
            .RegisterWebMessageReceivedHandler((object? sender, string message) =>
            {
                var window = sender as PhotinoWindow;
                _ = HandleWebMessageAsync(window, message);
            });

        // Load embedded resources if wwwroot doesn't exist
        if (useEmbeddedResources)
        {
            var assembly = typeof(Program).Assembly;
            var indexStream = assembly.GetManifestResourceStream("LoLHelperCS.frontend.dist.index.html");
            
            if (indexStream != null)
            {
                using var reader = new StreamReader(indexStream);
                var htmlContent = reader.ReadToEnd();
                
                try {
                    var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");
                    File.AppendAllText(logPath, $"[SUCCESS] Loading inlined HTML from embedded resources, length: {htmlContent.Length}\n");
                } catch {}
                
                // All JS/CSS are inlined, so LoadRawString works perfectly
                _window.LoadRawString(htmlContent);
            }
            else
            {
                try {
                    var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");
                    File.AppendAllText(logPath, "[ERROR] Failed to load index.html from embedded resources\n");
                } catch {}
            }
        }
        else
        {
            // Load the local index.html file
            _window.Load(localIndex);
        }

        _window.WaitForClose();
        _cts.Cancel();
        _pollingTimer?.Stop();
    }

    private static RpcHandler _rpcHandler = new(_connector);

    private static async Task HandleWebMessageAsync(PhotinoWindow? window, string message)
    {
        try
        {
            var msg = JsonSerializer.Deserialize<JsonElement>(message);
            
            // 检查是否是 RPC 请求
            if (RpcHandler.IsRpcRequest(msg))
            {
                await _rpcHandler.HandleAsync(window, msg);
                return;
            }
            
            // 原有的 action 处理逻辑
            string action = msg.TryGetProperty("action", out var actionProp) 
                ? actionProp.GetString() ?? "" : message;
            
            switch (action)
            {
                case "connect":
                    await HandleConnectAsync(window);
                    break;
                    
                case "get_game_info":
                    await HandleGetGameInfoAsync(window);
                    break;
                    
                case "get_mock_data":
                    await HandleGetMockDataAsync(window);
                    break;
                    
                case "start_polling":
                    StartPolling(window);
                    break;
                    
                case "stop_polling":
                    StopPolling();
                    break;
                    
                default:
                    // Legacy support for simple string messages
                    if (message == "connect")
                        await HandleConnectAsync(window);
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"HandleWebMessage error: {ex.Message}");
            SendError(window, ex.Message);
        }
    }

    private static async Task HandleConnectAsync(PhotinoWindow? window)
    {
        bool success = await _connector.ConnectAsync();
        var response = new { type = "status", connected = success };
        window?.SendWebMessage(JsonSerializer.Serialize(response));
        
        if (success)
        {
            // Get initial game phase
            var phase = await _connector.GetGamePhaseAsync();
            var phaseResponse = new { type = "game_phase", phase = phase ?? "None" };
            window?.SendWebMessage(JsonSerializer.Serialize(phaseResponse));
        }
    }

    private static async Task HandleGetGameInfoAsync(PhotinoWindow? window)
    {
        if (!_connector.IsConnected)
        {
            SendError(window, "Not connected to LCU");
            return;
        }
        
        var gameInfo = await _connector.GetGameInfoAsync();
        if (gameInfo != null)
        {
            var response = new { type = "game_info", data = gameInfo };
            window?.SendWebMessage(JsonSerializer.Serialize(response));
        }
        else
        {
            SendError(window, "No active game session");
        }
    }

    private static async Task HandleGetMockDataAsync(PhotinoWindow? window)
    {
        var mockData = await _connector.GetMockGameInfoAsync();
        var response = new { type = "game_info", data = mockData };
        window?.SendWebMessage(JsonSerializer.Serialize(response));
    }

    private static void StartPolling(PhotinoWindow? window)
    {
        _pollingTimer?.Stop();
        _pollingTimer = new System.Timers.Timer(3000); // Poll every 3 seconds
        _pollingTimer.Elapsed += async (s, e) =>
        {
            if (_connector.IsConnected)
            {
                var phase = await _connector.GetGamePhaseAsync();
                var response = new { type = "game_phase", phase = phase ?? "None" };
                window?.SendWebMessage(JsonSerializer.Serialize(response));
                
                // Auto-fetch game info when in game
                if (phase == "InProgress" || phase == "ChampSelect")
                {
                    await HandleGetGameInfoAsync(window);
                }
            }
        };
        _pollingTimer.Start();
    }

    private static void StopPolling()
    {
        _pollingTimer?.Stop();
        _pollingTimer?.Dispose();
        _pollingTimer = null;
    }

    private static void SendError(PhotinoWindow? window, string error)
    {
        var response = new { type = "error", message = error };
        window?.SendWebMessage(JsonSerializer.Serialize(response));
    }

    private static void HotkeyLoop()
    {
        // "Hold to Show" behavior (Polling)
        // Detect Alt (0x12) + Space (0x20)
        // Press Alt+Space to show, release to hide
        
        bool isVisible = true; // Start visible
        bool wasHotkeyPressed = false; // Track if hotkey was ever pressed

        while (!_cts.IsCancellationRequested)
        {
            // Check if Alt and Space are currently pressed
            bool altDown = (NativeMethods.GetAsyncKeyState(0x12) & 0x8000) != 0; 
            bool spaceDown = (NativeMethods.GetAsyncKeyState(0x20) & 0x8000) != 0;
            bool hotkeyPressed = altDown && spaceDown;

            if (hotkeyPressed)
            {
                wasHotkeyPressed = true;
                
                if (!isVisible && _window != null)
                {
                    // Show window
                    NativeMethods.ShowWindow(_window.WindowHandle, NativeMethods.SW_SHOWNORMAL);
                    NativeMethods.SetForegroundWindow(_window.WindowHandle);
                    isVisible = true;
                }
            }
            else if (wasHotkeyPressed && isVisible)
            {
                // Hotkey was pressed before and now released - hide window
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
