using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace LoLHelperCS.Lcu;

/// <summary>
/// 客户端查找工具（参考 Seraphine 实现）
/// </summary>
public static class ClientFinder
{
    /// <summary>
    /// 从注册表获取 LOL 安装路径（国服）
    /// </summary>
    public static string? GetLoLPathByRegistry()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Tencent\LOL");
            if (key != null)
            {
                var installPath = key.GetValue("InstallPath") as string;
                if (!string.IsNullOrEmpty(installPath))
                {
                    // 国服路径通常是 D:\lol\TCLS
                    var clientPath = Path.Combine(installPath, "TCLS", "Client.exe");
                    if (File.Exists(clientPath))
                    {
                        return clientPath;
                    }
                    
                    // 尝试其他可能的位置
                    var leagueClient = Path.Combine(installPath, "LeagueClient", "LeagueClient.exe");
                    if (File.Exists(leagueClient))
                    {
                        return leagueClient;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ClientFinder] Registry error: {ex.Message}");
        }
        
        return null;
    }

    /// <summary>
    /// 获取 LeagueClientUx 进程 PID
    /// </summary>
    public static int GetLolClientPid()
    {
        // 1. Process.GetProcessesByName (Internal, Faster)
        try
        {
            var processes = Process.GetProcessesByName("LeagueClientUx");
            if (processes.Length > 0)
            {
                return processes[0].Id;
            }
        }
        catch { }
        
        // 2. tasklist (External, Slower fallback)
        try
        {
            var output = RunCommand("tasklist", "/FI \"imagename eq LeagueClientUx.exe\" /NH");
            if (output.Contains("LeagueClientUx.exe"))
            {
                var match = Regex.Match(output, @"LeagueClientUx\.exe\s+(\d+)");
                if (match.Success && int.TryParse(match.Groups[1].Value, out var pid))
                {
                    return pid;
                }
            }
        }
        catch { }
        
        return 0;
    }

    /// <summary>
    /// 通过进程 PID 获取端口和 Token（使用 WMIC）
    /// </summary>
    public static (string? port, string? token) GetPortTokenByPid(int pid)
    {
        try
        {
            // 先尝试通过 Process 获取命令行
            var process = Process.GetProcessById(pid);
            // 使用 WMIC 获取命令行参数
            var output = RunCommand("wmic", $"process where processid={pid} get commandline /format:list");
            
            var portMatch = Regex.Match(output, @"--app-port=(\d+)");
            var tokenMatch = Regex.Match(output, @"--remoting-auth-token=([a-zA-Z0-9_-]+)");
            
            if (portMatch.Success && tokenMatch.Success)
            {
                return (portMatch.Groups[1].Value, tokenMatch.Groups[1].Value);
            }
        }
        catch { }
        
        return (null, null);
    }

    /// <summary>
    /// 自动检测并获取 LCU 连接信息
    /// </summary>
    public static (string? port, string? token) AutoDetect()
    {
        var pid = GetLolClientPid();
        if (pid > 0)
        {
            return GetPortTokenByPid(pid);
        }
        
        // 如果找不到进程，尝试从 lockfile 读取
        return GetFromLockfile();
    }

    /// <summary>
    /// 从 lockfile 获取连接信息
    /// </summary>
    public static (string? port, string? token) GetFromLockfile()
    {
        var possiblePaths = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
                "Riot Games", "League of Legends", "lockfile"),
            @"C:\Riot Games\League of Legends\lockfile",
            @"D:\Riot Games\League of Legends\lockfile",
        };
        
        foreach (var lockfilePath in possiblePaths)
        {
            if (File.Exists(lockfilePath))
            {
                try
                {
                    // lockfile 格式: LeagueClient:pid:port:token:https
                    using var fs = new FileStream(lockfilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var reader = new StreamReader(fs);
                    var content = reader.ReadToEnd();
                    var parts = content.Split(':');
                    
                    if (parts.Length >= 4)
                    {
                        return (parts[2], parts[3]);
                    }
                }
                catch { }
            }
        }
        
        return (null, null);
    }

    /// <summary>
    /// 查找 LOL 客户端可执行文件路径
    /// </summary>
    public static string? FindClientPath()
    {
        // 1. 先从注册表查找（国服）
        var regPath = GetLoLPathByRegistry();
        if (!string.IsNullOrEmpty(regPath))
        {
            return regPath;
        }
        
        // 2. 检查常见安装路径
        var commonPaths = new[]
        {
            // 国际服
            @"C:\Riot Games\Riot Client\RiotClientServices.exe",
            @"D:\Riot Games\Riot Client\RiotClientServices.exe",
            @"E:\Riot Games\Riot Client\RiotClientServices.exe",
            // 国服
            @"C:\英雄联盟\TCLS\Client.exe",
            @"D:\英雄联盟\TCLS\Client.exe",
            @"E:\英雄联盟\TCLS\Client.exe",
        };
        
        foreach (var path in commonPaths)
        {
            if (File.Exists(path))
            {
                return path;
            }
        }
        
        return null;
    }

    /// <summary>
    /// 启动 LOL 客户端
    /// </summary>
    public static bool StartClient(string? clientPath = null)
    {
        var path = clientPath ?? Settings.SettingsManager.Settings.LolClientPath;
        
        if (string.IsNullOrEmpty(path))
        {
            path = FindClientPath();
        }
        
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            return false;
        }
        
        try
        {
            // 保存路径
            Settings.SettingsManager.Update(s => s.LolClientPath = path);
            
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string RunCommand(string command, string arguments)
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return output;
        }
        catch
        {
            return "";
        }
    }
}
