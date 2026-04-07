using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TravelSearchApp.Models;

namespace TravelSearchApp.Services;

// Searches for hotels using Hotelbeds Hotel Booking API.
public class HotelSearchService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly string _baseUrl;

    // Maps common city names to Hotelbeds destination codes.
    private static readonly Dictionary<string, (string Code, string DisplayName)> DestinationCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["London"] = ("LON", "London, UK"),
        ["LON"] = ("LON", "London, UK"),
        ["Paris"] = ("PAR", "Paris, France"),
        ["PAR"] = ("PAR", "Paris, France"),
        ["New York"] = ("NYC", "New York, USA"),
        ["NYC"] = ("NYC", "New York, USA"),
        ["Dubai"] = ("DXB", "Dubai, UAE"),
        ["DXB"] = ("DXB", "Dubai, UAE"),
        ["Tokyo"] = ("TYO", "Tokyo, Japan"),
        ["TYO"] = ("TYO", "Tokyo, Japan"),
        ["Singapore"] = ("SIN", "Singapore"),
        ["SIN"] = ("SIN", "Singapore"),
        ["Barcelona"] = ("BCN", "Barcelona, Spain"),
        ["BCN"] = ("BCN", "Barcelona, Spain"),
        ["Rome"] = ("ROM", "Rome, Italy"),
        ["ROM"] = ("ROM", "Rome, Italy"),
        ["Berlin"] = ("BER", "Berlin, Germany"),
        ["BER"] = ("BER", "Berlin, Germany"),
        ["Amsterdam"] = ("AMS", "Amsterdam, Netherlands"),
        ["AMS"] = ("AMS", "Amsterdam, Netherlands"),
        ["Istanbul"] = ("IST", "Istanbul, Turkey"),
        ["IST"] = ("IST", "Istanbul, Turkey"),
        ["Bangkok"] = ("BKK", "Bangkok, Thailand"),
        ["BKK"] = ("BKK", "Bangkok, Thailand"),
        ["Sydney"] = ("SYD", "Sydney, Australia"),
        ["SYD"] = ("SYD", "Sydney, Australia"),
        ["Larnaca"] = ("LCA", "Larnaca, Cyprus"),
        ["LCA"] = ("LCA", "Larnaca, Cyprus"),
        ["Paphos"] = ("PFO", "Paphos, Cyprus"),
        ["PFO"] = ("PFO", "Paphos, Cyprus"),
        ["Madrid"] = ("MAD", "Madrid, Spain"),
        ["MAD"] = ("MAD", "Madrid, Spain"),
        ["Lisbon"] = ("LIS", "Lisbon, Portugal"),
        ["LIS"] = ("LIS", "Lisbon, Portugal"),
    };

    public HotelSearchService(string apiKey, string apiSecret, string baseUrl)
    {
        _httpClient = new HttpClient();
        _apiKey = apiKey;
        _apiSecret = apiSecret;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    // Searches for available hotels in a city with the given dates.
    public async Task<List<HotelInfo>> SearchHotelsAsync(string city, DateTime checkIn, DateTime checkOut)
    {
        if (!DestinationCodes.TryGetValue(city, out var dest))
            throw new Exception($"City '{city}' not recognized. Supported cities: {string.Join(", ", GetSupportedCities())}");

        var requestBody = new HotelAvailabilityRequest
        {
            Stay = new HBStay
            {
                CheckIn = checkIn.ToString("yyyy-MM-dd"),
                CheckOut = checkOut.ToString("yyyy-MM-dd")
            },
            Occupancies = new List<HBOccupancy>
            {
                new HBOccupancy { Rooms = 1, Adults = 1, Children = 0 }
            },
            Destination = new HBDestination { Code = dest.Code },
            Filter = new HBFilter { MaxHotels = 15, MaxRooms = 3, MaxRatesPerRoom = 2 }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/hotel-api/1.0/hotels");

        request.Headers.Add("Api-key", _apiKey);
        request.Headers.Add("X-Signature", GenerateSignature());
        request.Headers.Add("Accept", "application/json");
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Hotel search failed ({response.StatusCode}): {responseBody}");

        var result = JsonSerializer.Deserialize<HBAvailabilityResponse>(responseBody);
        return MapToHotelInfoList(result);
    }

    // SHA256(ApiKey + Secret + UnixTimestamp).
    private string GenerateSignature()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var toHash = $"{_apiKey}{_apiSecret}{timestamp}";
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(toHash));
        return Convert.ToHexStringLower(hashBytes);
    }

    // Returns supported city names.
    public static IEnumerable<string> GetSupportedCities()
    {
        return DestinationCodes
            .Where(kvp => kvp.Key.Length > 3)
            .Select(kvp => kvp.Value.DisplayName)
            .Distinct();
    }

    private static List<HotelInfo> MapToHotelInfoList(HBAvailabilityResponse? response)
    {
        var hotels = new List<HotelInfo>();
        if (response?.Hotels?.Hotels == null) return hotels;

        foreach (var hotel in response.Hotels.Hotels)
        {
            var firstRoom = hotel.Rooms?.FirstOrDefault();
            var firstRate = firstRoom?.Rates?.FirstOrDefault();

            hotels.Add(new HotelInfo
            {
                Name = hotel.Name ?? "N/A",
                Category = hotel.CategoryName ?? hotel.CategoryCode ?? "N/A",
                Destination = hotel.DestinationName ?? hotel.DestinationCode ?? "N/A",
                Zone = hotel.ZoneName ?? "N/A",
                MinRate = hotel.MinRate ?? "N/A",
                Currency = hotel.Currency ?? "N/A",
                RoomType = firstRoom?.Name ?? "N/A",
                BoardType = firstRate?.BoardName ?? firstRate?.BoardCode ?? "N/A",
                RoomPrice = firstRate?.Net ?? "N/A"
            });
        }

        return hotels;
    }
}
