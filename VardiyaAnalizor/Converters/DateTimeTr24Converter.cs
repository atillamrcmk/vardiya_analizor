using System.Globalization;
using System.Windows.Data;
using VardiyaAnalizor.Helpers;

namespace VardiyaAnalizor.Converters;

/// <summary>Tüm arayüzde tarih-saat 24 saat (HH:mm), AM/PM yok.</summary>
public sealed class DateTimeTr24Converter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dt)
            return dt.ToString("dd.MM.yyyy HH:mm", TrCulture.Culture);
        return "";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
