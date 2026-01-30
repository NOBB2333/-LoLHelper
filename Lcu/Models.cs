using System.Text.Json.Serialization;

namespace LoLHelperCS.Lcu;

/// <summary>
/// 段位信息
/// </summary>
public record RankInfo
{
    [JsonPropertyName("tier")]
    public string Tier { get; init; } = "Unranked";
    
    [JsonPropertyName("division")]
    public string Division { get; init; } = "";
    
    [JsonPropertyName("lp")]
    public int Lp { get; init; } = 0;
}

/// <summary>
/// 单双排/灵活组排 段位数据
/// </summary>
public record RankData
{
    [JsonPropertyName("solo")]
    public RankInfo Solo { get; init; } = new();
    
    [JsonPropertyName("flex")]
    public RankInfo Flex { get; init; } = new();
}

/// <summary>
/// 单局游戏信息
/// </summary>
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

/// <summary>
/// 召唤师信息
/// </summary>
public record SummonerInfo
{
    [JsonPropertyName("puuid")]
    public string Puuid { get; init; } = "";
    
    [JsonPropertyName("summonerId")]
    public long SummonerId { get; init; }
    
    [JsonPropertyName("summonerName")]
    public string SummonerName { get; init; } = "";
    
    [JsonPropertyName("gameName")]
    public string GameName { get; init; } = "";
    
    [JsonPropertyName("tagLine")]
    public string TagLine { get; init; } = "";
    
    [JsonPropertyName("championId")]
    public int ChampionId { get; init; }
    
    [JsonPropertyName("championName")]
    public string ChampionName { get; init; } = "";
    
    [JsonPropertyName("teamId")]
    public int TeamId { get; init; }
    
    [JsonPropertyName("cellId")]
    public int CellId { get; init; }
    
    [JsonPropertyName("rank")]
    public RankData Rank { get; init; } = new();
    
    [JsonPropertyName("winRate")]
    public double WinRate { get; init; }
    
    [JsonPropertyName("kda")]
    public double Kda { get; init; }
    
    [JsonPropertyName("recentGames")]
    public List<GameInfo> RecentGames { get; init; } = [];
}

/// <summary>
/// 游戏会话信息（当前对局所有玩家数据）
/// </summary>
public record GameSessionInfo
{
    [JsonPropertyName("gamePhase")]
    public string GamePhase { get; init; } = "";
    
    [JsonPropertyName("allySummoners")]
    public List<SummonerInfo> AllySummoners { get; init; } = [];
    
    [JsonPropertyName("enemySummoners")]
    public List<SummonerInfo> EnemySummoners { get; init; } = [];
}

/// <summary>
/// 英雄信息
/// </summary>
public record ChampionInfo
{
    [JsonPropertyName("id")]
    public int Id { get; init; }
    
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";
    
    [JsonPropertyName("alias")]
    public string Alias { get; init; } = "";
}

/// <summary>
/// LCU Session 响应数据结构
/// </summary>
public record LcuSessionResponse
{
    [JsonPropertyName("gameData")]
    public LcuGameData GameData { get; init; } = new();
}

public record LcuGameData
{
    [JsonPropertyName("teamOne")]
    public List<LcuParticipant> TeamOne { get; init; } = [];
    
    [JsonPropertyName("teamTwo")]
    public List<LcuParticipant> TeamTwo { get; init; } = [];
}

public record LcuParticipant
{
    [JsonPropertyName("puuid")]
    public string Puuid { get; init; } = "";
    
    [JsonPropertyName("summonerId")]
    public long SummonerId { get; init; }
    
    [JsonPropertyName("championId")]
    public int ChampionId { get; init; }
    
    [JsonPropertyName("summonerName")]
    public string SummonerName { get; init; } = "";
}
