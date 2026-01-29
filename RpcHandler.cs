using System;
using System.Text.Json;
using System.Threading.Tasks;
using Photino.NET;
using LoLHelperCS.Lcu;
using LoLHelperCS.Settings;

namespace LoLHelperCS;

/// <summary>
/// RPC 风格的消息处理器（类似 Go Wails）
/// 允许前端通过 Promise 调用后端方法并获取返回值
/// </summary>
public class RpcHandler
{
    private readonly LcuConnector _connector;

    public RpcHandler(LcuConnector connector)
    {
        _connector = connector;
    }

    /// <summary>
    /// 检查消息是否是 RPC 请求
    /// </summary>
    public static bool IsRpcRequest(JsonElement msg)
    {
        return msg.TryGetProperty("type", out var typeProp) && 
               typeProp.GetString() == "rpc_request";
    }

    /// <summary>
    /// 处理 RPC 请求
    /// </summary>
    public async Task HandleAsync(PhotinoWindow? window, JsonElement msg)
    {
        string id = msg.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
        string method = msg.TryGetProperty("method", out var methodProp) ? methodProp.GetString() ?? "" : "";
        JsonElement? param = msg.TryGetProperty("params", out var paramProp) ? paramProp : null;
        
        object? result = null;
        string? error = null;
        
        try
        {
            result = method switch
            {
                // 连接相关
                "connect" => await Connect(),
                "getGamePhase" => await GetGamePhase(),
                "getGameInfo" => await GetGameInfo(),
                "getMockData" => await GetMockData(),
                "getStatus" => GetStatus(),
                
                // 自动对局相关
                "acceptMatch" => await AcceptMatch(),
                "getReadyCheckStatus" => await GetReadyCheckStatus(),
                "getChampSelectSession" => await GetChampSelectSession(),
                "selectChampion" => await SelectChampion(param),
                "banChampion" => await BanChampion(param),
                "getChampions" => await GetChampions(),
                
                // 客户端启动
                "startLolClient" => StartLolClient(),
                "findLolClientPath" => FindLolClientPath(),
                
                // 设置
                "getSettings" => GetSettings(),
                "saveSettings" => SaveSettings(param),
                
                _ => throw new NotSupportedException($"Unknown RPC method: {method}")
            };
        }
        catch (Exception ex)
        {
            error = ex.Message;
        }
        
        // 发送 RPC 响应
        var response = new { type = "rpc_response", id, result, error };
        window?.SendWebMessage(JsonSerializer.Serialize(response));
    }

    // =========== 连接相关 ===========

    private async Task<bool> Connect()
    {
        return await _connector.ConnectAsync();
    }

    private async Task<string> GetGamePhase()
    {
        return await _connector.GetGamePhaseAsync() ?? "None";
    }

    private async Task<GameSessionInfo?> GetGameInfo()
    {
        if (!_connector.IsConnected)
            throw new InvalidOperationException("Not connected to LCU");
        return await _connector.GetGameInfoAsync();
    }

    private async Task<GameSessionInfo> GetMockData()
    {
        return await _connector.GetMockGameInfoAsync();
    }

    private object GetStatus()
    {
        return new { connected = _connector.IsConnected };
    }

    // =========== 自动对局相关 ===========

    private async Task<bool> AcceptMatch()
    {
        return await _connector.AutoMatch.AcceptMatchAsync();
    }

    private async Task<object?> GetReadyCheckStatus()
    {
        var status = await _connector.AutoMatch.GetReadyCheckStatusAsync();
        // 返回原始 JSON 字符串，让前端解析
        if (status != null)
        {
            using var doc = System.Text.Json.JsonDocument.Parse(status);
            return doc.RootElement.Clone();
        }
        return null;
    }

    private async Task<object?> GetChampSelectSession()
    {
        var session = await _connector.AutoMatch.GetChampSelectSessionAsync();
        // 返回原始 JSON 字符串，让前端解析
        if (session != null)
        {
            using var doc = System.Text.Json.JsonDocument.Parse(session);
            return doc.RootElement.Clone();
        }
        return null;
    }

    private async Task<bool> SelectChampion(JsonElement? param)
    {
        if (param == null) return false;
        var p = param.Value;
        int actionId = p.TryGetProperty("actionId", out var a) ? a.GetInt32() : 0;
        int championId = p.TryGetProperty("championId", out var c) ? c.GetInt32() : 0;
        bool complete = p.TryGetProperty("complete", out var comp) && comp.GetBoolean();
        return await _connector.AutoMatch.SelectChampionAsync(actionId, championId, complete);
    }

    private async Task<bool> BanChampion(JsonElement? param)
    {
        if (param == null) return false;
        var p = param.Value;
        int actionId = p.TryGetProperty("actionId", out var a) ? a.GetInt32() : 0;
        int championId = p.TryGetProperty("championId", out var c) ? c.GetInt32() : 0;
        bool complete = p.TryGetProperty("complete", out var comp) && comp.GetBoolean();
        return await _connector.AutoMatch.BanChampionAsync(actionId, championId, complete);
    }

    private async Task<object> GetChampions()
    {
        return await _connector.AutoMatch.GetChampionsAsync();
    }

    // =========== 客户端启动 ===========

    private bool StartLolClient()
    {
        return _connector.StartLolClient();
    }

    private string? FindLolClientPath()
    {
        return _connector.FindLolClientPath();
    }

    // =========== 设置 ===========

    private AppSettings GetSettings()
    {
        return SettingsManager.Settings;
    }

    private bool SaveSettings(JsonElement? param)
    {
        if (param == null) return false;
        
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(param.Value.GetRawText());
            if (settings != null)
            {
                SettingsManager.Save(settings);
                return true;
            }
        }
        catch { }
        
        return false;
    }
}

