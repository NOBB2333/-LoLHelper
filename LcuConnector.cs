using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text.Json; // Fix missing import

namespace LoLHelperCS;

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
                BaseAddress = new Uri($"https://127.0.0.1:{_port}/")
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

    public async Task<string?> GetSummonerAsync()
    {
        if (!IsConnected) return null;
        
        // Mock data for Mac matching Vue Interface
        if (!OperatingSystem.IsWindows() && _token == "mock-token")
        {
            await Task.Delay(500); // Simulate network
            var mockData = new[] {
                new {
                    puuid = "1",
                    name = "Hide on bush",
                    level = 888,
                    icon = "profileicon/3587.png",
                    rankInfo = new {
                        solo = new { tier = "CHALLENGER", division = "I", lp = 1350, icon = "" },
                        flex = new { tier = "GRANDMASTER", division = "I", lp = 600, icon = "" }
                    },
                    kda = new[] { 6.5, 2.0, 9.1 },
                    recentGames = new[] {
                        new { championId = 1, win = true, kills = 12, deaths = 1, assists = 10 },
                        new { championId = 2, win = false, kills = 4, deaths = 5, assists = 3 }
                    }
                },
                new {
                    puuid = "2",
                    name = "Faker",
                    level = 999,
                    icon = "profileicon/1.png",
                    rankInfo = new {
                        solo = new { tier = "CHALLENGER", division = "I", lp = 2000, icon = "" },
                        flex = new { tier = "CHALLENGER", division = "I", lp = 1000, icon = "" }
                    },
                    kda = new[] { 10.0, 1.0, 15.0 },
                    recentGames = new[] {
                        new { championId = 3, win = true, kills = 20, deaths = 0, assists = 10 },
                        new { championId = 4, win = true, kills = 15, deaths = 2, assists = 15 }
                    }
                }
            };
            return JsonSerializer.Serialize(mockData);
        }

        // Real Implementation (Needs expansion to fetch Rank/Match History)
        // For now, on Windows, just return simple summoner or expand later
        try
        {
             // This is incomplete for the new UI. 
             // We need to implement proper multiple API calls (Summoner -> Rank -> Match History)
             // For this step, I will only implement the Mock part fully.
            var response = await _httpClient.GetAsync("/lol-summoner/v1/current-summoner");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
        }
        catch
        {
            // ignore
        }
        return null;
    }

    private (string port, string token) GetLcuInfo()
    {
        if (OperatingSystem.IsWindows())
        {
            return GetLcuInfoWindows();
        }
        else
        {
            // Fallback for Mac/Linux development (Requires 'ps' command or manual input)
            // For now, return empty or mock
            return (null, null);
        }
    }

    private (string port, string token) GetLcuInfoWindows()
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
