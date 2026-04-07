using System.Text.Json.Serialization;

namespace TravelSearchApp.Models;

// parsed flight offer for display.
public class FlightInfo
{
    public string Airline { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public int Stops { get; set; }
    public string Price { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string CabinClass { get; set; } = string.Empty;
}

// Duffel Offer Request
public class OfferRequestBody
{
    [JsonPropertyName("data")]
    public OfferRequestData Data { get; set; } = new();
}

public class OfferRequestData
{
    [JsonPropertyName("slices")]
    public List<SliceRequest> Slices { get; set; } = new();

    [JsonPropertyName("passengers")]
    public List<PassengerRequest> Passengers { get; set; } = new();

    [JsonPropertyName("cabin_class")]
    public string? CabinClass { get; set; }
}

public class SliceRequest
{
    [JsonPropertyName("origin")]
    public string Origin { get; set; } = string.Empty;

    [JsonPropertyName("destination")]
    public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("departure_date")]
    public string DepartureDate { get; set; } = string.Empty;
}

public class PassengerRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "adult";
}

// Duffel Offer Request Response

public class OfferRequestResponse
{
    [JsonPropertyName("data")]
    public OfferRequestResponseData? Data { get; set; }
}

public class OfferRequestResponseData
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("offers")]
    public List<Offer>? Offers { get; set; }
}

public class Offer
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("total_amount")]
    public string? TotalAmount { get; set; }

    [JsonPropertyName("total_currency")]
    public string? TotalCurrency { get; set; }

    [JsonPropertyName("owner")]
    public OfferOwner? Owner { get; set; }

    [JsonPropertyName("slices")]
    public List<OfferSlice>? Slices { get; set; }
}

public class OfferOwner
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("iata_code")]
    public string? IataCode { get; set; }
}

public class OfferSlice
{
    [JsonPropertyName("duration")]
    public string? Duration { get; set; }

    [JsonPropertyName("origin")]
    public Location? Origin { get; set; }

    [JsonPropertyName("destination")]
    public Location? Destination { get; set; }

    [JsonPropertyName("segments")]
    public List<OfferSegment>? Segments { get; set; }
}

public class Location
{
    [JsonPropertyName("iata_code")]
    public string? IataCode { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("iata_city_code")]
    public string? IataCityCode { get; set; }
}

public class OfferSegment
{
    [JsonPropertyName("departing_at")]
    public string? DepartingAt { get; set; }

    [JsonPropertyName("arriving_at")]
    public string? ArrivingAt { get; set; }

    [JsonPropertyName("origin")]
    public Location? Origin { get; set; }

    [JsonPropertyName("destination")]
    public Location? Destination { get; set; }

    [JsonPropertyName("operating_carrier")]
    public Carrier? OperatingCarrier { get; set; }

    [JsonPropertyName("marketing_carrier")]
    public Carrier? MarketingCarrier { get; set; }

    [JsonPropertyName("marketing_carrier_flight_number")]
    public string? MarketingCarrierFlightNumber { get; set; }

    [JsonPropertyName("operating_carrier_flight_number")]
    public string? OperatingCarrierFlightNumber { get; set; }

    [JsonPropertyName("passengers")]
    public List<SegmentPassenger>? Passengers { get; set; }
}

public class Carrier
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("iata_code")]
    public string? IataCode { get; set; }
}

public class SegmentPassenger
{
    [JsonPropertyName("cabin_class")]
    public string? CabinClass { get; set; }

    [JsonPropertyName("cabin_class_marketing_name")]
    public string? CabinClassMarketingName { get; set; }
}
