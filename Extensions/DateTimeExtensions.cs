using DNTPersianUtils.Core;
using System.Globalization;

namespace FactoryDashboard.Extensions;

public static class DateTimeExtensions
{
    /// <summary>
    /// تبدیل تاریخ به شمسی یا میلادی بر اساس زبان فعلی کاربر (فقط تاریخ)
    /// </summary>
    public static string ToLocalDateString(this DateTime date)
    {
        var culture = CultureInfo.CurrentUICulture.Name;

        if (culture.StartsWith("fa"))
        {
            // تبدیل به تاریخ شمسی (مثلاً 1405/09/17)
            return date.ToPersianDateTextify() ?? date.ToString("yyyy/MM/dd");
        }

        // میلادی برای انگلیسی
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// تبدیل تاریخ به شمسی یا میلادی (تاریخ + ساعت)
    /// </summary>
    public static string ToLocalDateTimeString(this DateTime date)
    {
        var culture = CultureInfo.CurrentUICulture.Name;

        if (culture.StartsWith("fa"))
        {
            var persianDate = date.ToPersianDateTextify() ?? date.ToString("yyyy/MM/dd");
            return $"{persianDate} - {date:HH:mm}";
        }

        return date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }
}