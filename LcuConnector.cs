using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LoLHelperCS;

#region Data Models

public record RankInfo
{
    [JsonPropertyName("tier")]
    public string Tier { get; init; } = "Unranked";
    
    [JsonPropertyName("division")]
    public string Division { get; init; } = "";
    
    [JsonPropertyName("lp")]
    public int Lp { get; init; } = 0;
}

public record RankData
{
    [JsonPropertyName("solo")]
    public RankInfo Solo { get; init; } = new();
    
    [JsonPropertyName("flex")]
    public RankInfo Flex { get; init; } = new();
}

public record GameInfo
{
    [JsonPropertyName("gameId")]
    public long GameId { get; init; }
    
    [JsonPropertyName("championId")]
    public int ChampionId { get; init; }
    
    [JsonPropertyName("championName")]
    public string ChampionName { get; init; } = "";
    
    [JsonPropertyName("win")]
    public bool Win { get; init; }
    
    [JsonPropertyName("kills")]
    public int Kills { get; init; }
    
    [JsonPropertyName("deaths")]
    public int Deaths { get; init; }
    
    [JsonPropertyName("assists")]
    public int Assists { get; init; }
    
    [JsonPropertyName("queueId")]
    public int QueueId { get; init; }
    
    [JsonPropertyName("gameMode")]
    public string GameMode { get; init; } = "";
    
    [JsonPropertyName("gameDuration")]
    public int GameDuration { get; init; }
    
    [JsonPropertyName("remake")]
    public bool Remake { get; init; }
}

public record SummonerInfo
{
    [JsonPropertyName("puuid")]
    public string Puuid { get; init; } = "";
    
    [JsonPropertyName("summonerId")]
    public long SummonerId { get; init; }
    
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";
    
    [JsonPropertyName("tagLine")]
    public string TagLine { get; init; } = "";
    
    [JsonPropertyName("level")]
    public int Level { get; init; }
    
    [JsonPropertyName("iconId")]
    public int IconId { get; init; }
    
    [JsonPropertyName("championId")]
    public int ChampionId { get; init; }
    
    [JsonPropertyName("teamId")]
    public int TeamId { get; init; } // 100 = blue, 200 = red
    
    [JsonPropertyName("rankInfo")]
    public RankData RankInfo { get; init; } = new();
    
    [JsonPropertyName("kda")]
    public double[] Kda { get; init; } = [0, 0, 0]; // K, D, A
    
    [JsonPropertyName("recentGames")]
    public List<GameInfo> RecentGames { get; init; } = [];
    
    [JsonPropertyName("winRate")]
    public double WinRate { get; init; }
}

public record GameSessionInfo
{
    [JsonPropertyName("gamePhase")]
    public string GamePhase { get; init; } = "";
    
    [JsonPropertyName("allySummoners")]
    public List<SummonerInfo> AllySummoners { get; init; } = [];
    
    [JsonPropertyName("enemySummoners")]
    public List<SummonerInfo> EnemySummoners { get; init; } = [];
}

#endregion

public class LcuConnector
{
    private string? _port;
    private string? _token;
    private HttpClient? _httpClient;
    public bool IsConnected => !string.IsNullOrEmpty(_token);

    public async Task<bool> ConnectAsync()
    {
        try
        {
            var (port, token) = GetLcuInfo();
            if (string.IsNullOrEmpty(port) || string.IsNullOrEmpty(token))
            {
                return false;
            }

            _port = port;
            _token = token;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri($"https://127.0.0.1:{_port}/"),
                Timeout = TimeSpan.FromSeconds(10)
            };

            var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"riot:{_token}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get current game phase
    /// </summary>
    public async Task<string?> GetGamePhaseAsync()
    {
        if (!IsConnected || _httpClient == null) return null;
        
        try
        {
            var response = await _httpClient.GetAsync("/lol-gameflow/v1/gameflow-phase");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return json.Trim('"');
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Get game session info (for InProgress/ChampSelect phases)
    /// </summary>
    public async Task<JsonElement?> GetGameSessionAsync()
    {
        if (!IsConnected || _httpClient == null) return null;
        
        try
        {
            var response = await _httpClient.GetAsync("/lol-gameflow/v1/session");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Get current summoner info
    /// </summary>
    public async Task<JsonElement?> GetCurrentSummonerAsync()
    {
        if (!IsConnected || _httpClient == null) return null;
        
        try
        {
            var response = await _httpClient.GetAsync("/lol-summoner/v1/current-summoner");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Get summoner by summoner ID
    /// </summary>
    public async Task<JsonElement?> GetSummonerByIdAsync(long summonerId)
    {
        if (!IsConnected || _httpClient == null) return null;
        
        try
        {
            var response = await _httpClient.GetAsync($"/lol-summoner/v1/summoners/{summonerId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Get ranked stats by PUUID
    /// </summary>
    public async Task<RankData> GetRankedStatsByPuuidAsync(string puuid)
    {
        if (!IsConnected || _httpClient == null) 
            return new RankData();
        
        try
        {
            var response = await _httpClient.GetAsync($"/lol-ranked/v1/ranked-stats/{puuid}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(json);
                
                if (data.TryGetProperty("queueMap", out var queueMap))
                {
                    var solo = ParseRankQueue(queueMap, "RANKED_SOLO_5x5");
                    var flex = ParseRankQueue(queueMap, "RANKED_FLEX_SR");
                    return new RankData { Solo = solo, Flex = flex };
                }
            }
        }
        catch { }
        return new RankData();
    }

    private static RankInfo ParseRankQueue(JsonElement queueMap, string queueType)
    {
        try
        {
            if (queueMap.TryGetProperty(queueType, out var queue))
            {
                var tier = queue.GetProperty("tier").GetString() ?? "";
                var division = queue.GetProperty("division").GetString() ?? "";
                var lp = queue.TryGetProperty("leaguePoints", out var lpProp) ? lpProp.GetInt32() : 0;
                
                if (string.IsNullOrEmpty(tier))
                {
                    return new RankInfo { Tier = "Unranked", Division = "", Lp = 0 };
                }
                
                // Convert tier to title case
                tier = char.ToUpper(tier[0]) + tier[1..].ToLower();
                if (division == "NA") division = "";
                
                return new RankInfo { Tier = tier, Division = division, Lp = lp };
            }
        }
        catch { }
        return new RankInfo();
    }

    /// <summary>
    /// Get match history by PUUID
    /// </summary>
    public async Task<List<GameInfo>> GetMatchHistoryByPuuidAsync(string puuid, int count = 10)
    {
        if (!IsConnected || _httpClient == null) 
            return [];
        
        var games = new List<GameInfo>();
        
        try
        {
            var response = await _httpClient.GetAsync(
                $"/lol-match-history/v1/products/lol/{puuid}/matches?begIndex=0&endIndex={count}");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(json);
                
                if (data.TryGetProperty("games", out var gamesData) && 
                    gamesData.TryGetProperty("games", out var gamesList))
                {
                    foreach (var game in gamesList.EnumerateArray())
                    {
                        games.Add(ParseGameInfo(game));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetMatchHistoryByPuuidAsync error: {ex.Message}");
        }
        
        return games;
    }

    private static GameInfo ParseGameInfo(JsonElement game)
    {
        try
        {
            var participants = game.GetProperty("participants");
            var participant = participants[0]; // The target player
            var stats = participant.GetProperty("stats");
            
            return new GameInfo
            {
                GameId = game.GetProperty("gameId").GetInt64(),
                ChampionId = participant.GetProperty("championId").GetInt32(),
                Win = stats.GetProperty("win").GetBoolean(),
                Kills = stats.GetProperty("kills").GetInt32(),
                Deaths = stats.GetProperty("deaths").GetInt32(),
                Assists = stats.GetProperty("assists").GetInt32(),
                QueueId = game.TryGetProperty("queueId", out var q) ? q.GetInt32() : 0,
                GameMode = game.TryGetProperty("gameMode", out var m) ? m.GetString() ?? "" : "",
                GameDuration = game.TryGetProperty("gameDuration", out var d) ? d.GetInt32() : 0,
                Remake = stats.TryGetProperty("gameEndedInEarlySurrender", out var r) && r.GetBoolean()
            };
        }
        catch
        {
            return new GameInfo();
        }
    }

    /// <summary>
    /// Get all 10 players info during game (InProgress phase)
    /// </summary>
    public async Task<GameSessionInfo?> GetGameInfoAsync()
    {
        var session = await GetGameSessionAsync();
        if (session == null) return null;
        
        var sessionData = session.Value;
        
        try
        {
            // Get current summoner to determine ally/enemy
            var currentSummoner = await GetCurrentSummonerAsync();
            long currentSummonerId = 0;
            if (currentSummoner != null && currentSummoner.Value.TryGetProperty("summonerId", out var sidProp))
            {
                currentSummonerId = sidProp.GetInt64();
            }
            
            // Get game data from session
            if (!sessionData.TryGetProperty("gameData", out var gameData))
                return null;
            
            var phase = sessionData.TryGetProperty("phase", out var phaseProp) 
                ? phaseProp.GetString() ?? "" : "";
            
            // Get team info
            List<JsonElement> teamOne = [];
            List<JsonElement> teamTwo = [];
            
            if (gameData.TryGetProperty("teamOne", out var t1))
            {
                teamOne = t1.EnumerateArray().ToList();
            }
            if (gameData.TryGetProperty("teamTwo", out var t2))
            {
                teamTwo = t2.EnumerateArray().ToList();
            }
            
            // Determine which team is ally
            bool currentInTeamOne = teamOne.Any(p => 
                p.TryGetProperty("summonerId", out var sid) && sid.GetInt64() == currentSummonerId);
            
            var allyTeam = currentInTeamOne ? teamOne : teamTwo;
            var enemyTeam = currentInTeamOne ? teamTwo : teamOne;
            
            // Parse all summoners concurrently
            var allyTasks = allyTeam.Select(p => ParseSummonerFromSession(p, 100)).ToList();
            var enemyTasks = enemyTeam.Select(p => ParseSummonerFromSession(p, 200)).ToList();
            
            var allySummoners = (await Task.WhenAll(allyTasks)).Where(s => s != null).Cast<SummonerInfo>().ToList();
            var enemySummoners = (await Task.WhenAll(enemyTasks)).Where(s => s != null).Cast<SummonerInfo>().ToList();
            
            return new GameSessionInfo
            {
                GamePhase = phase,
                AllySummoners = allySummoners,
                EnemySummoners = enemySummoners
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetGameInfoAsync error: {ex.Message}");
            return null;
        }
    }

    private async Task<SummonerInfo?> ParseSummonerFromSession(JsonElement player, int teamId)
    {
        try
        {
            long summonerId = player.TryGetProperty("summonerId", out var sidProp) ? sidProp.GetInt64() : 0;
            if (summonerId == 0) return null;
            
            // Get full summoner info
            var summonerData = await GetSummonerByIdAsync(summonerId);
            if (summonerData == null) return null;
            
            var summoner = summonerData.Value;
            string puuid = summoner.TryGetProperty("puuid", out var puuidProp) ? puuidProp.GetString() ?? "" : "";
            
            if (string.IsNullOrEmpty(puuid) || puuid == "00000000-0000-0000-0000-000000000000")
                return null;
            
            string name = summoner.TryGetProperty("gameName", out var gn) && gn.ValueKind != JsonValueKind.Null
                ? gn.GetString() ?? ""
                : summoner.TryGetProperty("displayName", out var dn) ? dn.GetString() ?? "" : "";
            
            string tagLine = summoner.TryGetProperty("tagLine", out var tl) ? tl.GetString() ?? "" : "";
            int level = summoner.TryGetProperty("summonerLevel", out var lvl) ? lvl.GetInt32() : 0;
            int iconId = summoner.TryGetProperty("profileIconId", out var icon) ? icon.GetInt32() : 1;
            int championId = player.TryGetProperty("championId", out var cid) ? cid.GetInt32() : 0;
            
            // Get rank info
            var rankInfo = await GetRankedStatsByPuuidAsync(puuid);
            
            // Get match history
            var recentGames = await GetMatchHistoryByPuuidAsync(puuid, 10);
            
            // Calculate KDA and win rate
            double kills = 0, deaths = 0, assists = 0;
            int wins = 0;
            foreach (var game in recentGames)
            {
                kills += game.Kills;
                deaths += game.Deaths;
                assists += game.Assists;
                if (game.Win && !game.Remake) wins++;
            }
            
            double winRate = recentGames.Count > 0 ? (double)wins / recentGames.Count(g => !g.Remake) * 100 : 0;
            
            return new SummonerInfo
            {
                Puuid = puuid,
                SummonerId = summonerId,
                Name = name,
                TagLine = tagLine,
                Level = level,
                IconId = iconId,
                ChampionId = championId,
                TeamId = teamId,
                RankInfo = rankInfo,
                Kda = [kills, deaths, assists],
                RecentGames = recentGames,
                WinRate = winRate
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ParseSummonerFromSession error: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Get mock data for development (10 players)
    /// </summary>
    public async Task<GameSessionInfo> GetMockGameInfoAsync()
    {
        await Task.Delay(300); // Simulate network
        
        var mockNames = new[] { "Hide on bush", "Faker", "ShowMaker", "Chovy", "Zeus", 
                                "Canyon", "Keria", "Gumayusi", "Deft", "BeryL" };
        var tiers = new[] { "Challenger", "Grandmaster", "Master", "Diamond", "Emerald" };
        var random = new Random();
        
        var allySummoners = new List<SummonerInfo>();
        var enemySummoners = new List<SummonerInfo>();
        
        for (int i = 0; i < 10; i++)
        {
            var games = new List<GameInfo>();
            for (int j = 0; j < 10; j++)
            {
                games.Add(new GameInfo
                {
                    GameId = random.Next(100000, 999999),
                    ChampionId = random.Next(1, 200),
                    Win = random.Next(0, 2) == 1,
                    Kills = random.Next(0, 20),
                    Deaths = random.Next(0, 12),
                    Assists = random.Next(0, 25),
                    QueueId = 420,
                    Remake = false
                });
            }
            
            double kills = games.Sum(g => g.Kills);
            double deaths = games.Sum(g => g.Deaths);
            double assists = games.Sum(g => g.Assists);
            int wins = games.Count(g => g.Win);
            
            var summoner = new SummonerInfo
            {
                Puuid = $"puuid-{i}",
                SummonerId = 10000 + i,
                Name = mockNames[i],
                TagLine = $"KR{random.Next(1, 9)}",
                Level = random.Next(100, 999),
                IconId = random.Next(1, 50),
                ChampionId = random.Next(1, 200),
                TeamId = i < 5 ? 100 : 200,
                RankInfo = new RankData
                {
                    Solo = new RankInfo 
                    { 
                        Tier = tiers[random.Next(0, tiers.Length)], 
                        Division = random.Next(1, 5) == 1 ? "" : $"{random.Next(1, 5)}", 
                        Lp = random.Next(0, 100) 
                    },
                    Flex = new RankInfo 
                    { 
                        Tier = tiers[random.Next(0, tiers.Length)], 
                        Division = random.Next(1, 5) == 1 ? "" : $"{random.Next(1, 5)}", 
                        Lp = random.Next(0, 100) 
                    }
                },
                Kda = [kills, deaths, assists],
                RecentGames = games,
                WinRate = wins * 10.0
            };
            
            if (i < 5)
                allySummoners.Add(summoner);
            else
                enemySummoners.Add(summoner);
        }
        
        return new GameSessionInfo
        {
            GamePhase = "InProgress",
            AllySummoners = allySummoners,
            EnemySummoners = enemySummoners
        };
    }

    private (string? port, string? token) GetLcuInfo()
    {
        if (OperatingSystem.IsWindows())
        {
            return GetLcuInfoWindows();
        }
        else if (OperatingSystem.IsMacOS())
        {
            return GetLcuInfoMac();
        }
        else
        {
            // Linux or other - return mock for development
            return ("mock", "mock-token");
        }
    }

    private (string? port, string? token) GetLcuInfoWindows()
    {
        // 1. First try WMIC (Standard way)
        var (port, token) = GetLcuInfoViaWmic();
        if (!string.IsNullOrEmpty(port) && !string.IsNullOrEmpty(token))
            return (port, token);

        // 2. Fallback to PowerShell (If WMIC is disabled/broken)
        return GetLcuInfoViaPowerShell();
    }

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

            return ParseLcuInfoFromCommandLine(output);
        }
        catch
        {
            return (null, null);
        }
    }

    private (string? port, string? token) GetLcuInfoViaPowerShell()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = "-NoProfile -Command \"Get-CimInstance Win32_Process -Filter \\\"Name = 'LeagueClientUx.exe'\\\" | Select-Object -ExpandProperty CommandLine\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            return ParseLcuInfoFromCommandLine(output);
        }
        catch
        {
            return (null, null);
        }
    }

    private (string? port, string? token) ParseLcuInfoFromCommandLine(string output)
    {
        if (string.IsNullOrWhiteSpace(output)) return (null, null);

        // More robust regex patterns
        var portMatch = Regex.Match(output, @"--app-port=(\d+)");
        var tokenMatch = Regex.Match(output, @"--remoting-auth-token=([\w-]+)");

        if (portMatch.Success && tokenMatch.Success)
        {
            return (portMatch.Groups[1].Value, tokenMatch.Groups[1].Value);
        }
        
        return (null, null);
    }

    private (string? port, string? token) GetLcuInfoMac()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = "-c \"ps aux | grep LeagueClientUx | grep -v grep\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (string.IsNullOrWhiteSpace(output)) return (null, null);

            var portMatch = Regex.Match(output, "--app-port=([0-9]+)");
            var tokenMatch = Regex.Match(output, "--remoting-auth-token=([a-zA-Z0-9_-]+)");

            if (portMatch.Success && tokenMatch.Success)
            {
                return (portMatch.Groups[1].Value, tokenMatch.Groups[1].Value);
            }
        }
        catch
        {
            // generic catch
        }
        return (null, null);
    }
}
