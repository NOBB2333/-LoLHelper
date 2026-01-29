using System;
using System.Text.Json;
using System.Threading.Tasks;
using Photino.NET;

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
                "connect" => await Connect(),
                "getGamePhase" => await GetGamePhase(),
                "getGameInfo" => await GetGameInfo(),
                "getMockData" => await GetMockData(),
                "getStatus" => GetStatus(),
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

    // =========== RPC 方法实现 ===========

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
}
