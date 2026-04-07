using Microsoft.Extensions.Configuration;
using TravelSearchApp.Services;

namespace TravelSearchApp;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // Initialize Flights
        var duffelToken = configuration["Duffel:AccessToken"]
            ?? throw new Exception("Duffel access token not configured in appsettings.json.");
        var duffelBaseUrl = configuration["Duffel:BaseUrl"] ?? "https://api.duffel.com";
        var duffelClient = new DuffelApiClient(duffelToken, duffelBaseUrl);
        var flightService = new FlightSearchService(duffelClient);

        PrintHeader();

        var running = true;
        while (running)
        {
            await HandleFlightSearch(flightService);
        }
    }

    static void PrintHeader()
    {
        Console.WriteLine("   Flights: Duffel API ");
        Console.ResetColor();
        Console.WriteLine();
    }

    static async Task HandleFlightSearch(FlightSearchService flightService)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- Flight Search (Duffel API) ---");
        Console.ResetColor();

        Console.Write("Enter origin IATA code (e.g. JFK, LHR): ");
        var origin = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.Write("Enter destination IATA code (e.g. LHR, CDG): ");
        var destination = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.Write("Enter departure date (yyyy-MM-dd): ");
        var dateInput = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(destination))
        {
            Console.WriteLine("Origin and destination are required.\n");
            return;
        }

        if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var departureDate))
        {
            Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.\n");
            return;
        }

        if (departureDate <= DateTime.Today)
        {
            Console.WriteLine("Departure date must be in the future.\n");
            return;
        }

        Console.WriteLine($"\nSearching flights from {origin} to {destination} on {departureDate:yyyy-MM-dd}...\n");

        try
        {
            var flights = await flightService.SearchFlightsAsync(origin, destination, departureDate);

            if (flights.Count == 0)
            {
                Console.WriteLine("No flights found for the given criteria.\n");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Found {flights.Count} flight offer(s):\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"{"#",-4} {"Flight",-10} {"Airline",-22} {"From",-6} {"To",-6} {"Departure",-18} {"Arrival",-18} {"Duration",-10} {"Stops",-6} {"Price",-12}");
            Console.WriteLine(new string('-', 116));
            Console.ResetColor();

            for (var i = 0; i < flights.Count; i++)
            {
                var f = flights[i];
                Console.WriteLine(
                    $"{i + 1,-4} {f.FlightNumber,-10} {Truncate(f.Airline, 20),-22} " +
                    $"{f.Origin,-6} {f.Destination,-6} " +
                    $"{f.DepartureTime,-18} {f.ArrivalTime,-18} " +
                    $"{f.Duration,-10} {f.Stops,-6} {f.Price} {f.Currency}");
            }

            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}\n");
            Console.ResetColor();
        }
    }

    static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 2)] + "..";
}
