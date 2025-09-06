class Program
{
    static void Main()
    {
        
        var lines = File.ReadAllLines(@"C:\Users\Gebruiker\source\repos\Management\In\booking.csv")
                        .Select(l => l.Replace("]]", "]"))
                        .ToArray();

        using var reader = new StringReader(string.Join(Environment.NewLine, lines));

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = "]",
            PrepareHeaderForMatch = args => args.Header.Trim(),
            MissingFieldFound = null,
            HeaderValidated = null
        };

        using var csv = new CsvReader(reader, config);

        // Register the mapping
        csv.Context.RegisterClassMap<BookingMap>();

        var bookings = csv.GetRecords<BookingCsv>().ToList();

        // Example: print a few fields
        foreach (var booking in bookings)
        {
            Console.WriteLine($"{booking.ReferenceNumber} | {booking.GuestName} | {booking.Amount} | {booking.Net}");
        }
    }
}
