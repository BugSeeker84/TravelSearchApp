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

        // Initialize Hotels
        var hbApiKey = configuration["Hotelbeds:ApiKey"]
            ?? throw new Exception("Hotelbeds API Key not configured in appsettings.json.");
        var hbApiSecret = configuration["Hotelbeds:ApiSecret"]
            ?? throw new Exception("Hotelbeds API Secret not configured in appsettings.json.");
        var hbBaseUrl = configuration["Hotelbeds:BaseUrl"] ?? "https://api.test.hotelbeds.com";
        var hotelService = new HotelSearchService(hbApiKey, hbApiSecret, hbBaseUrl);

        PrintHeader();

        var running = true;
        while (running)
        {
            PrintMenu();
            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    await HandleFlightSearch(flightService);
                    break;
                case "2":
                    await HandleHotelSearch(hotelService);
                    break;
                case "3":
                    running = false;
                    Console.WriteLine("\nThank you for using TravelSearchApp. Goodbye!\n");
                    break;
                default:
                    Console.WriteLine("\nInvalid option. Please enter 1, 2, or 3.\n");
                    break;
            }
        }
    }

    static void PrintHeader()
    {
        Console.WriteLine("              TRAVEL SEARCH APPLICATION");
        Console.WriteLine("   Flights: Duffel API  |  Hotels: Hotelbeds API");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("-------- Main Menu --------");
        Console.ResetColor();
        Console.WriteLine("  1. Search for Flights");
        Console.WriteLine("  2. Search for Hotels");
        Console.WriteLine("  3. Exit");
        Console.Write("\nSelect an option: ");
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

    static async Task HandleHotelSearch(HotelSearchService hotelService)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- Hotel Search (Hotelbeds API) ---");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Supported cities: " + string.Join(", ", HotelSearchService.GetSupportedCities()));
        Console.ResetColor();

        Console.Write("\nEnter city name or code (e.g. London, PAR, NYC): ");
        var city = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter check-in date (yyyy-MM-dd): ");
        var checkInInput = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter check-out date (yyyy-MM-dd): ");
        var checkOutInput = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City is required.\n");
            return;
        }

        if (!DateTime.TryParseExact(checkInInput, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var checkIn) ||
            !DateTime.TryParseExact(checkOutInput, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var checkOut))
        {
            Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.\n");
            return;
        }

        if (checkOut <= checkIn)
        {
            Console.WriteLine("Check-out date must be after check-in date.\n");
            return;
        }

        if (checkIn <= DateTime.Today)
        {
            Console.WriteLine("Check-in date must be in the future.\n");
            return;
        }

        Console.WriteLine($"\nSearching hotels in {city} ({checkIn:yyyy-MM-dd} to {checkOut:yyyy-MM-dd})...\n");

        try
        {
            var hotels = await hotelService.SearchHotelsAsync(city, checkIn, checkOut);

            if (hotels.Count == 0)
            {
                Console.WriteLine("No hotels found for the given criteria.\n");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Found {hotels.Count} hotel(s):\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"{"#",-4} {"Hotel Name",-30} {"Category",-14} {"Destination",-18} {"Zone",-16} {"Min Price",-14} {"Room Type",-20} {"Board",-16} {"Room Price",-12}");
            Console.WriteLine(new string('-', 148));
            Console.ResetColor();

            for (var i = 0; i < hotels.Count; i++)
            {
                var h = hotels[i];
                var minPriceDisplay = h.MinRate != "N/A" ? $"{h.MinRate} {h.Currency}" : "N/A";
                var roomPriceDisplay = h.RoomPrice != "N/A" ? $"{h.RoomPrice} {h.Currency}" : "N/A";

                Console.WriteLine(
                    $"{i + 1,-4} {Truncate(h.Name, 28),-30} {Truncate(h.Category, 12),-14} " +
                    $"{Truncate(h.Destination, 16),-18} {Truncate(h.Zone, 14),-16} " +
                    $"{minPriceDisplay,-14} {Truncate(h.RoomType, 18),-20} " +
                    $"{Truncate(h.BoardType, 14),-16} {roomPriceDisplay,-12}");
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
