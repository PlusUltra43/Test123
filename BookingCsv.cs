using CsvHelper.Configuration;
public class BookingCsv
{
    public string Type { get; set; }
    public string ReferenceNumber { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime Checkout { get; set; }
    public string GuestName { get; set; }
    public string ReservationStatus { get; set; }
    public string Currency { get; set; }
    public string PaymentStatus { get; set; }
    public decimal Amount { get; set; }
    public decimal Commission { get; set; }
    public decimal PaymentCharge { get; set; }
    public decimal Net { get; set; }
    public DateTime PayoutDate { get; set; }
    public string PayoutID { get; set; }
}


public sealed class BookingMap : ClassMap<BookingCsv>
{
    public BookingMap()
    {
        Map(m => m.Type).Name("Type");
        Map(m => m.ReferenceNumber).Name("Reference number");
        Map(m => m.CheckIn).Name("Check-in").TypeConverter<ExcelDateConverter>(); ;
        Map(m => m.Checkout).Name("Checkout").TypeConverter<ExcelDateConverter>(); ;
        Map(m => m.GuestName).Name("Guest name");
        Map(m => m.ReservationStatus).Name("Reservation status");
        Map(m => m.Currency).Name("Currency");
        Map(m => m.PaymentStatus).Name("Payment status");
        Map(m => m.Amount).Name("Amount");
        Map(m => m.Commission).Name("Commission");
        Map(m => m.PaymentCharge).Name("Payment charge"); // trims extra brackets
        Map(m => m.Net).Name("Net");
        Map(m => m.PayoutDate).Name("Payout date").TypeConverter<ExcelDateConverter>(); ;
        Map(m => m.PayoutID).Name("Payout ID");
    }
}