using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LoLHelperCS;

public class LcuConnector
{
    private string _port;
    private string _token;
    private HttpClient _httpClient;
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
        try
        {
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
