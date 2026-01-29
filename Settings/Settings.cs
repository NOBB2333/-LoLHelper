using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LoLHelperCS.Settings;

/// <summary>
/// 应用设置（自动对局相关）
/// </summary>
public class AppSettings
{
    /// <summary>自动接受对局</summary>
    [JsonPropertyName("autoAcceptMatch")]
    public bool AutoAcceptMatch { get; set; } = false;
    
    /// <summary>自动接受延迟（秒）</summary>
    [JsonPropertyName("autoAcceptDelay")]
    public int AutoAcceptDelay { get; set; } = 0;
    
    /// <summary>自动选择英雄 ID（0=不自动选）</summary>
    [JsonPropertyName("autoPickChampionId")]
    public int AutoPickChampionId { get; set; } = 0;
    
    /// <summary>自动禁用英雄 ID（0=不自动禁）</summary>
    [JsonPropertyName("autoBanChampionId")]
    public int AutoBanChampionId { get; set; } = 0;
    
    /// <summary>LOL 客户端安装路径</summary>
    [JsonPropertyName("lolClientPath")]
    public string LolClientPath { get; set; } = "";
}

/// <summary>
/// 设置管理器
/// </summary>
public static class SettingsManager
{
    private static readonly string SettingsPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, 
        "settings.json"
    );
    
    private static AppSettings? _settings;
    
    /// <summary>
    /// 获取当前设置
    /// </summary>
    public static AppSettings Settings
    {
        get
        {
            _settings ??= Load();
            return _settings;
        }
    }
    
    /// <summary>
    /// 加载设置
    /// </summary>
    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Settings] Load error: {ex.Message}");
        }
        
        return new AppSettings();
    }
    
    /// <summary>
    /// 保存设置
    /// </summary>
    public static void Save(AppSettings settings)
    {
        try
        {
            _settings = settings;
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(SettingsPath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Settings] Save error: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 更新设置
    /// </summary>
    public static void Update(Action<AppSettings> updateAction)
    {
        var settings = Settings;
        updateAction(settings);
        Save(settings);
    }
}
