using System.Text.Json.Serialization;

namespace TravelSearchApp.Models;

// parsed hotel result for console display.
public class HotelInfo
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string MinRate { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public string BoardType { get; set; } = string.Empty;
    public string RoomPrice { get; set; } = string.Empty;
}

// Hotelbeds Availability Request
public class HotelAvailabilityRequest
{
    [JsonPropertyName("stay")]
    public HBStay Stay { get; set; } = new();

    [JsonPropertyName("occupancies")]
    public List<HBOccupancy> Occupancies { get; set; } = new();

    [JsonPropertyName("destination")]
    public HBDestination? Destination { get; set; }

    [JsonPropertyName("geolocation")]
    public HBGeolocation? Geolocation { get; set; }

    [JsonPropertyName("filter")]
    public HBFilter? Filter { get; set; }
}

public class HBStay
{
    [JsonPropertyName("checkIn")]
    public string CheckIn { get; set; } = string.Empty;

    [JsonPropertyName("checkOut")]
    public string CheckOut { get; set; } = string.Empty;
}

public class HBOccupancy
{
    [JsonPropertyName("rooms")]
    public int Rooms { get; set; } = 1;

    [JsonPropertyName("adults")]
    public int Adults { get; set; } = 1;

    [JsonPropertyName("children")]
    public int Children { get; set; } = 0;
}

public class HBDestination
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;
}

public class HBGeolocation
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("radius")]
    public int Radius { get; set; } = 20;

    [JsonPropertyName("unit")]
    public string Unit { get; set; } = "km";
}

public class HBFilter
{
    [JsonPropertyName("maxHotels")]
    public int MaxHotels { get; set; } = 15;

    [JsonPropertyName("maxRooms")]
    public int MaxRooms { get; set; } = 3;

    [JsonPropertyName("maxRatesPerRoom")]
    public int MaxRatesPerRoom { get; set; } = 3;
}

// Hotelbeds Availability Response

public class HBAvailabilityResponse
{
    [JsonPropertyName("hotels")]
    public HBHotelsContainer? Hotels { get; set; }
}

public class HBHotelsContainer
{
    [JsonPropertyName("checkIn")]
    public string? CheckIn { get; set; }

    [JsonPropertyName("checkOut")]
    public string? CheckOut { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("hotels")]
    public List<HBHotel>? Hotels { get; set; }
}

public class HBHotel
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonPropertyName("categoryName")]
    public string? CategoryName { get; set; }

    [JsonPropertyName("destinationCode")]
    public string? DestinationCode { get; set; }

    [JsonPropertyName("destinationName")]
    public string? DestinationName { get; set; }

    [JsonPropertyName("zoneCode")]
    public int ZoneCode { get; set; }

    [JsonPropertyName("zoneName")]
    public string? ZoneName { get; set; }

    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }

    [JsonPropertyName("minRate")]
    public string? MinRate { get; set; }

    [JsonPropertyName("maxRate")]
    public string? MaxRate { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("rooms")]
    public List<HBRoom>? Rooms { get; set; }
}

public class HBRoom
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("rates")]
    public List<HBRate>? Rates { get; set; }
}

public class HBRate
{
    [JsonPropertyName("rateKey")]
    public string? RateKey { get; set; }

    [JsonPropertyName("rateType")]
    public string? RateType { get; set; }

    [JsonPropertyName("net")]
    public string? Net { get; set; }

    [JsonPropertyName("boardCode")]
    public string? BoardCode { get; set; }

    [JsonPropertyName("boardName")]
    public string? BoardName { get; set; }

    [JsonPropertyName("rooms")]
    public int Rooms { get; set; }

    [JsonPropertyName("adults")]
    public int Adults { get; set; }

    [JsonPropertyName("children")]
    public int Children { get; set; }

    [JsonPropertyName("paymentType")]
    public string? PaymentType { get; set; }
}
