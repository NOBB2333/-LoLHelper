using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LoLHelperCS.Lcu;

/// <summary>
/// LCU 连接器核心类 - 负责与 League Client 通信
/// </summary>
public class LcuConnector
{
    private string? _port;
    private string? _token;
    private HttpClient? _client;
    private string _baseUrl = "";

    public bool IsConnected => !string.IsNullOrEmpty(_token) && _client != null;

    // 子 API
    public AutoMatchApi AutoMatch { get; private set; } = null!;

    public LcuConnector()
    {
        AutoMatch = new AutoMatchApi(this);
    }

    #region 连接管理

    public async Task<bool> ConnectAsync()
    {
        try
        {
            // 使用 ClientFinder 自动检测
            var (port, token) = ClientFinder.AutoDetect();
            
            if (string.IsNullOrEmpty(port) || string.IsNullOrEmpty(token))
            {
                // 备用方法
                (port, token) = GetLcuInfoViaWmic();
            }
            
            if (string.IsNullOrEmpty(port) || string.IsNullOrEmpty(token))
            {
                return false;
            }

            _port = port;
            _token = token;
            _baseUrl = $"https://127.0.0.1:{_port}";

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            _client = new HttpClient(handler)
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromSeconds(10)
            };

            var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"riot:{_token}"));
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LCU] Connection failed: {ex.Message}");
            return false;
        }
    }

    public void Disconnect()
    {
        _client?.Dispose();
        _client = null;
        _port = null;
        _token = null;
    }

    #endregion

    #region HTTP 方法

    public async Task<string?> GetStringAsync(string endpoint)
    {
        if (!IsConnected || _client == null) return null;
        return await _client.GetStringAsync(endpoint);
    }

    public async Task<HttpResponseMessage?> PostAsync(string endpoint, HttpContent content)
    {
        if (!IsConnected || _client == null) return null;
        return await _client.PostAsync(endpoint, content);
    }

    public async Task<HttpResponseMessage?> PatchAsync(string endpoint, HttpContent content)
    {
        if (!IsConnected || _client == null) return null;
        var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint) { Content = content };
        return await _client.SendAsync(request);
    }

    #endregion

    #region 游戏状态

    public async Task<string?> GetGamePhaseAsync()
    {
        if (!IsConnected || _client == null) return null;
        
        try
        {
            var response = await _client.GetAsync("/lol-gameflow/v1/gameflow-phase");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return json.Trim('"');
            }
        }
        catch { }
        return null;
    }

    public async Task<GameSessionInfo?> GetGameInfoAsync()
    {
        if (!IsConnected || _client == null) return null;
        
        try
        {
            var phase = await GetGamePhaseAsync();
            if (phase is not ("ChampSelect" or "InProgress" or "ReadyCheck"))
            {
                return null;
            }

            var sessionResponse = await _client.GetAsync("/lol-gameflow/v1/session");
            if (!sessionResponse.IsSuccessStatusCode) return null;

            var sessionJson = await sessionResponse.Content.ReadAsStringAsync();
            using var sessionDoc = JsonDocument.Parse(sessionJson);
            var root = sessionDoc.RootElement;

            var participants = new List<SummonerInfo>();
            
            if (root.TryGetProperty("gameData", out var gameData) &&
                gameData.TryGetProperty("teamOne", out var teamOne) &&
                gameData.TryGetProperty("teamTwo", out var teamTwo))
            {
                await ParseTeamParticipants(teamOne, participants, 100);
                await ParseTeamParticipants(teamTwo, participants, 200);
            }

            return new GameSessionInfo
            {
                GamePhase = phase ?? "",
                AllySummoners = participants.Where(p => p.TeamId == 100).ToList(),
                EnemySummoners = participants.Where(p => p.TeamId == 200).ToList()
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LCU] GetGameInfo error: {ex.Message}");
            return null;
        }
    }

    private async Task ParseTeamParticipants(JsonElement team, List<SummonerInfo> list, int teamId)
    {
        foreach (var member in team.EnumerateArray())
        {
            var puuid = member.TryGetProperty("puuid", out var p) ? p.GetString() ?? "" : "";
            var summonerId = member.TryGetProperty("summonerId", out var s) ? s.GetInt64() : 0;
            var championId = member.TryGetProperty("championId", out var c) ? c.GetInt32() : 0;
            var summonerName = member.TryGetProperty("summonerName", out var n) ? n.GetString() ?? "" : "";

            var info = new SummonerInfo
            {
                Puuid = puuid,
                SummonerId = summonerId,
                ChampionId = championId,
                SummonerName = summonerName,
                TeamId = teamId
            };

            list.Add(info);
        }
    }

    #endregion

    #region 客户端启动

    public string? FindLolClientPath() => ClientFinder.FindClientPath();
    public bool StartLolClient(string? path = null) => ClientFinder.StartClient(path);

    #endregion

    #region Mock 数据

    public Task<GameSessionInfo> GetMockGameInfoAsync()
    {
        var random = new Random();
        var tiers = new[] { "Iron", "Bronze", "Silver", "Gold", "Platinum", "Diamond", "Master", "Grandmaster", "Challenger" };
        var divisions = new[] { "I", "II", "III", "IV" };

        SummonerInfo CreateMockSummoner(int cellId, int teamId)
        {
            var tier = tiers[random.Next(tiers.Length)];
            var isMasterPlus = tier is "Master" or "Grandmaster" or "Challenger";
            
            return new SummonerInfo
            {
                Puuid = Guid.NewGuid().ToString(),
                SummonerId = random.Next(10000, 99999),
                SummonerName = $"Player{cellId + 1}",
                GameName = $"Player{cellId + 1}",
                TagLine = "KR1",
                ChampionId = random.Next(1, 165),
                TeamId = teamId,
                CellId = cellId,
                Rank = new RankData
                {
                    Solo = new RankInfo 
                    { 
                        Tier = tier, 
                        Division = isMasterPlus ? "" : divisions[random.Next(divisions.Length)],
                        Lp = random.Next(0, 100)
                    }
                },
                WinRate = Math.Round(40 + random.NextDouble() * 30, 1),
                Kda = Math.Round(1.5 + random.NextDouble() * 4, 2),
                RecentGames = Enumerable.Range(0, 10)
                    .Select(_ => new GameInfo { Win = random.Next(2) == 1 })
                    .ToList()
            };
        }

        return Task.FromResult(new GameSessionInfo
        {
            GamePhase = "ChampSelect",
            AllySummoners = Enumerable.Range(0, 5).Select(i => CreateMockSummoner(i, 100)).ToList(),
            EnemySummoners = Enumerable.Range(5, 5).Select(i => CreateMockSummoner(i, 200)).ToList()
        });
    }

    #endregion

    #region 私有方法

    private (string? port, string? token) GetLcuInfoViaWmic()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "wmic",
                    Arguments = "process where name='LeagueClientUx.exe' get commandline",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (string.IsNullOrWhiteSpace(output)) return (null, null);

            var portMatch = Regex.Match(output, @"--app-port=(\d+)");
            var tokenMatch = Regex.Match(output, @"--remoting-auth-token=([\w-]+)");

            if (portMatch.Success && tokenMatch.Success)
            {
                return (portMatch.Groups[1].Value, tokenMatch.Groups[1].Value);
            }
        }
        catch { }
        
        return (null, null);
    }

    #endregion
}
