using System.Globalization;

namespace ParkingLotApp.utils
{
    public static class DateTimeParser
    {
        public static DateTime Parse(string input)
        {
            var format = "d MMM h:mm tt yyyy";
            return DateTime.ParseExact(input, format, CultureInfo.InvariantCulture);
        }
    }
}
