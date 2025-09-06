public class AirbnbCsv
{
    public string Date { get; set; }
    public string ArrivingByDate { get; set; }
    public string Type { get; set; }
    public string ConfirmationCode { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Nights { get; set; }
    public string Guest { get; set; }
    public string Listing { get; set; }
    public string Details { get; set; }
    public string ReferenceCode { get; set; }
    public string Currency { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidOut { get; set; }
    public decimal ServiceFee { get; set; }
    public decimal FastPayFee { get; set; }
    public decimal CleaningFee { get; set; }
    public decimal GrossEarnings { get; set; }
    public decimal OccupancyTaxes { get; set; }
    public int EarningsYear { get; set; }
}

public class AirbnbCsvMap : ClassMap<AirbnbCsv>
{
    public AirbnbCsvMap()
    {
        Map(m => m.Date).Name("Date");
        Map(m => m.ArrivingByDate).Name("Arriving by date");
        Map(m => m.Type).Name("Type");
        Map(m => m.ConfirmationCode).Name("Confirmation code");
        Map(m => m.BookingDate).Name("Booking date");
        Map(m => m.StartDate).Name("Start date");
        Map(m => m.EndDate).Name("End date");
        Map(m => m.Nights).Name("Nights");
        Map(m => m.Guest).Name("Guest");
        Map(m => m.Listing).Name("Listing");
        Map(m => m.Details).Name("Details");
        Map(m => m.ReferenceCode).Name("Reference code");
        Map(m => m.Currency).Name("Currency");
        Map(m => m.Amount).Name("Amount");
        Map(m => m.PaidOut).Name("Paid out");
        Map(m => m.ServiceFee).Name("Service fee");
        Map(m => m.FastPayFee).Name("Fast pay fee");
        Map(m => m.CleaningFee).Name("Cleaning fee");
        Map(m => m.GrossEarnings).Name("Gross earnings");
        Map(m => m.OccupancyTaxes).Name("Occupancy taxes");
        Map(m => m.EarningsYear).Name("Earnings year");
    }
}