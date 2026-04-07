using System.Text;
using System.Text.Json;
using TravelSearchApp.Models;

namespace TravelSearchApp.Services;

// Searches for flights.
public class FlightSearchService
{
    private readonly DuffelApiClient _client;

    public FlightSearchService(DuffelApiClient client)
    {
        _client = client;
    }

    /// Searche for one-way flights between origin and destination on given date.
    public async Task<List<FlightInfo>> SearchFlightsAsync(string origin, string destination, DateTime departureDate)
    {
        var requestBody = new OfferRequestBody
        {
            Data = new OfferRequestData
            {
                Slices = new List<SliceRequest>
                {
                    new SliceRequest
                    {
                        Origin = origin,
                        Destination = destination,
                        DepartureDate = departureDate.ToString("yyyy-MM-dd")
                    }
                },
                Passengers = new List<PassengerRequest>
                {
                    new PassengerRequest { Type = "adult" }
                },
                CabinClass = "economy"
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.HttpClient.PostAsync($"{_client.BaseUrl}/air/offer_requests", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Flight search failed ({response.StatusCode}): {responseBody}");

        var result = JsonSerializer.Deserialize<OfferRequestResponse>(responseBody);
        return MapToFlightInfoList(result);
    }

    private static List<FlightInfo> MapToFlightInfoList(OfferRequestResponse? response)
    {
        var flights = new List<FlightInfo>();
        if (response?.Data?.Offers == null) return flights;

        foreach (var offer in response.Data.Offers.Take(15))
        {
            if (offer.Slices == null || offer.Slices.Count == 0) continue;

            var slice = offer.Slices[0];
            if (slice.Segments == null || slice.Segments.Count == 0) continue;

            var firstSegment = slice.Segments[0];
            var lastSegment = slice.Segments[^1];

            var airlineName = offer.Owner?.Name ?? firstSegment.OperatingCarrier?.Name ?? "Unknown";
            var airlineCode = offer.Owner?.IataCode ?? firstSegment.OperatingCarrier?.IataCode ?? "";
            var flightNum = firstSegment.MarketingCarrierFlightNumber ?? firstSegment.OperatingCarrierFlightNumber ?? "";
            var cabinClass = firstSegment.Passengers?.FirstOrDefault()?.CabinClassMarketingName
                          ?? firstSegment.Passengers?.FirstOrDefault()?.CabinClass
                          ?? "Economy";

            flights.Add(new FlightInfo
            {
                Airline = airlineName,
                FlightNumber = $"{airlineCode}{flightNum}",
                Origin = firstSegment.Origin?.IataCode ?? slice.Origin?.IataCode ?? "N/A",
                Destination = lastSegment.Destination?.IataCode ?? slice.Destination?.IataCode ?? "N/A",
                DepartureTime = FormatDateTime(firstSegment.DepartingAt),
                ArrivalTime = FormatDateTime(lastSegment.ArrivingAt),
                Duration = FormatDuration(slice.Duration),
                Stops = slice.Segments.Count - 1,
                Price = offer.TotalAmount ?? "N/A",
                Currency = offer.TotalCurrency ?? "N/A",
                CabinClass = cabinClass
            });
        }

        return flights;
    }

    private static string FormatDateTime(string? isoDateTime)
    {
        if (string.IsNullOrEmpty(isoDateTime)) return "N/A";
        return DateTime.TryParse(isoDateTime, out var dt) ? dt.ToString("yyyy-MM-dd HH:mm") : isoDateTime;
    }

    /// Converts ISO 8601 duration to readable format.
    private static string FormatDuration(string? isoDuration)
    {
        if (string.IsNullOrEmpty(isoDuration)) return "N/A";
        try
        {
            var duration = System.Xml.XmlConvert.ToTimeSpan(isoDuration);
            return duration.TotalHours >= 1
                ? $"{(int)duration.TotalHours}h {duration.Minutes}m"
                : $"{duration.Minutes}m";
        }
        catch
        {
            return isoDuration;
        }
    }
}
