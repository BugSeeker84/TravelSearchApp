# TravelSearchApp

Console app that pulls flight and hotel data from real travel supplier APIs.

Built with C# / .NET 10. Uses [Duffel](https://duffel.com/) for flights and [Hotelbeds](https://developer.hotelbeds.com/) for hotels.

## What it does

1. **Flight search** -- pick an origin, destination, and date. The app hits the Duffel Offer Requests API and prints a table with airlines, flight numbers, times, stops, and prices.
2. **Hotel search** -- pick a city and dates. The app queries Hotelbeds availability and shows hotel names, star ratings, room types, board types, and nightly rates.

## Getting started

You'll need the .NET 10 SDK and API keys from both providers (both have free tiers).

### API keys

**Duffel (flights)**
- Create an account at https://duffel.com
- Go to More > Developers > Access Tokens and generate a test token

**Hotelbeds (hotels)**
- Register at https://developer.hotelbeds.com/register
- You'll get an API key and secret in the dashboard under My API Keys

### Configuration

Drop your keys into `appsettings.json`:

```json
{
  "Duffel": {
    "AccessToken": "duffel_test_...",
    "BaseUrl": "https://api.duffel.com"
  },
  "Hotelbeds": {
    "ApiKey": "your_key",
    "ApiSecret": "your_secret",
    "BaseUrl": "https://api.test.hotelbeds.com"
  }
}
```

Then build and run:

```
cd TravelSearchApp
dotnet build
dotnet run
```

## How to use it

The app shows a simple menu. Pick 1 for flights, 2 for hotels, 3 to quit.

For flights, enter IATA airport codes like `JFK`, `LHR`, `CDG` and a departure date.

For hotels, enter a city name or code. Currently supported:
London, Paris, New York, Dubai, Tokyo, Singapore, Barcelona, Rome, Berlin, Amsterdam, Istanbul, Bangkok, Sydney, Larnaca, Paphos, Madrid, Lisbon (also accepts short codes like `LON`, `PAR`, `NYC`).

## Project layout

```
TravelSearchApp/
  Program.cs                 -- entry point, menu logic, console output
  appsettings.json           -- API credentials
  Models/
    FlightModels.cs          -- Duffel request/response DTOs
    HotelModels.cs           -- Hotelbeds request/response DTOs
  Services/
    DuffelApiClient.cs       -- sets up HttpClient with Duffel auth headers
    FlightSearchService.cs   -- builds the offer request, parses results
    HotelSearchService.cs    -- builds availability request, handles Hotelbeds auth
```

## Dependencies

- `Microsoft.Extensions.Configuration` (+ `.Json`, `.Binder`) for reading appsettings

Everything else is built-in (`HttpClient`, `System.Text.Json`, `System.Security.Cryptography`).

## A few things to know

- Duffel test mode returns flights from a fake airline called "Duffel Airways" (code ZZ). That's expected.
- Hotelbeds test environment gives back real hotel data but won't actually book anything.
- Hotelbeds auth works by hashing `ApiKey + Secret + unix timestamp` with SHA256 and sending it as the `X-Signature` header. Duffel just uses a bearer token.
- Don't commit `appsettings.json` with real keys to a public repo.

For testing purposes, I store a test API key in `appsettings.json`.
