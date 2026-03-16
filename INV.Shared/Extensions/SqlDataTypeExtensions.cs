namespace INV.Shared.Extensions;

public static class SqlDataTypeExtensions
{
    public static string AsString(this object? obj) => (string)obj!;

    public static Guid AsGuid(this object obj)
    {
        try
        {
            return Guid.Parse(obj.ToString()!);
        }
        catch
        {
            return new Guid();
        }
    }

    public static bool AsBool(this object obj) => (bool)obj;

    public static int AsInt(this object obj) => (int)obj;
    public static long AsLong(this object obj) => (long)obj;

    public static DateTime AsDateTime(this object obj) => (DateTime)obj;

    public static DateOnly AsDateOnly(this object obj) => (DateOnly)obj;

    public static decimal AsDecimal(this object obj) => (decimal)obj;
    public static float AsFloat(this object obj) => (float)obj;

    public static DateOnly AsDateOnly(this DateTime dateTime) => new(dateTime.Year, dateTime.Month, dateTime.Day);
}