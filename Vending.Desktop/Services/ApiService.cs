using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace Vending.Desktop.Services;

public class ApiService
{
    private readonly HttpClient _http = new();

    public ApiService()
    {
        _http.BaseAddress = new Uri(ApiSettings.BaseUrl);
        if (!string.IsNullOrEmpty(ApiSettings.JwtToken))
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", ApiSettings.JwtToken);
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        var response = await _http.GetAsync(endpoint);
        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(json);
    }

    public async Task<string> PostAsync(string endpoint, object data)
    {
        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(endpoint, content);
        return await response.Content.ReadAsStringAsync();
    }
    public async Task<string> GetStringAsync(string endpoint)
    {
        var response = await _http.GetAsync(endpoint);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task DeleteAsync(string endpoint)
    {
        await _http.DeleteAsync(endpoint);
    }
    public async Task PutAsync(string endpoint, object data)
    {
        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        await _http.PutAsync(endpoint, content);
    }
}