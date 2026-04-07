namespace TravelSearchApp.Services;

// configured HttpClient with Duffel API authentication headers.
public class DuffelApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public DuffelApiClient(string accessToken, string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
        _httpClient.DefaultRequestHeaders.Add("Duffel-Version", "v2");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    public string BaseUrl => _baseUrl;
    public HttpClient HttpClient => _httpClient;
}
