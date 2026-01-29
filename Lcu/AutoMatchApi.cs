using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LoLHelperCS.Lcu;

/// <summary>
/// 自动对局 API（自动接受、选英雄、禁英雄）
/// </summary>
public class AutoMatchApi
{
    private readonly LcuConnector _connector;

    public AutoMatchApi(LcuConnector connector)
    {
        _connector = connector;
    }

    /// <summary>
    /// 接受对局
    /// </summary>
    public async Task<bool> AcceptMatchAsync()
    {
        if (!_connector.IsConnected) return false;
        
        try
        {
            var response = await _connector.PostAsync(
                "/lol-matchmaking/v1/ready-check/accept",
                new StringContent("", Encoding.UTF8, "application/json")
            );
            return response?.IsSuccessStatusCode ?? false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取对局准备状态
    /// </summary>
    public async Task<string?> GetReadyCheckStatusAsync()
    {
        if (!_connector.IsConnected) return null;
        
        try
        {
            return await _connector.GetStringAsync("/lol-matchmaking/v1/ready-check");
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 获取选人阶段会话
    /// </summary>
    public async Task<string?> GetChampSelectSessionAsync()
    {
        if (!_connector.IsConnected) return null;
        
        try
        {
            return await _connector.GetStringAsync("/lol-champ-select/v1/session");
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 选择英雄
    /// </summary>
    public async Task<bool> SelectChampionAsync(int actionId, int championId, bool complete = false)
    {
        if (!_connector.IsConnected) return false;
        
        try
        {
            var data = new { championId, type = "pick", completed = complete };
            var content = new StringContent(
                JsonSerializer.Serialize(data),
                Encoding.UTF8,
                "application/json"
            );
            
            var response = await _connector.PatchAsync(
                $"/lol-champ-select/v1/session/actions/{actionId}",
                content
            );
            return response?.IsSuccessStatusCode ?? false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 禁用英雄
    /// </summary>
    public async Task<bool> BanChampionAsync(int actionId, int championId, bool complete = false)
    {
        if (!_connector.IsConnected) return false;
        
        try
        {
            var data = new { championId, type = "ban", completed = complete };
            var content = new StringContent(
                JsonSerializer.Serialize(data),
                Encoding.UTF8,
                "application/json"
            );
            
            var response = await _connector.PatchAsync(
                $"/lol-champ-select/v1/session/actions/{actionId}",
                content
            );
            return response?.IsSuccessStatusCode ?? false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取拥有的英雄列表
    /// </summary>
    public async Task<List<ChampionInfo>> GetChampionsAsync()
    {
        if (!_connector.IsConnected) return [];
        
        try
        {
            var response = await _connector.GetStringAsync(
                "/lol-champions/v1/owned-champions-minimal"
            );
            
            if (response == null) return [];
            
            using var doc = JsonDocument.Parse(response);
            
            var champions = new List<ChampionInfo>();
            foreach (var champ in doc.RootElement.EnumerateArray())
            {
                champions.Add(new ChampionInfo
                {
                    Id = champ.GetProperty("id").GetInt32(),
                    Name = champ.GetProperty("name").GetString() ?? "",
                    Alias = champ.TryGetProperty("alias", out var alias) ? alias.GetString() ?? "" : ""
                });
            }
            return champions.OrderBy(c => c.Name).ToList();
        }
        catch
        {
            return [];
        }
    }
}
