

public class ExcelDateConverter : DefaultTypeConverter
{
    public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
    {
        if (double.TryParse(text, out double excelSerial))
        {
            return DateTime.FromOADate(excelSerial);
        }

        return base.ConvertFromString(text, row, memberMapData);
    }
}
