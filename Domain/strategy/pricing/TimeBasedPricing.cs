using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.strategy.pricing
{
    public class TimeBasedPricing : IPricingStrategy
    {
        // Peak period hours (e.g., 8:00 to 17:00)
        private static readonly TimeSpan PeakStart = new TimeSpan(8, 0, 0);
        private static readonly TimeSpan PeakEnd = new TimeSpan(17, 0, 0);

        private bool IsPeak(TimeSpan time)
        {
            return time >= PeakStart && time <= PeakEnd;
        }

        public double CalculateFee(VehicleType type, DateTime entryTime, DateTime exitTime)
        {
            if (exitTime < entryTime)
                throw new ArgumentException("Exit time before entry time");

            var duration = exitTime - entryTime;
            var totalHours = Math.Ceiling(duration.TotalMinutes / 60.0);

            int peakHours = 0;
            int nonPeakHours = 0;

            var cursor = new DateTime(entryTime.Year, entryTime.Month, entryTime.Day, entryTime.Hour, 0, 0);

            for (int i = 0; i < totalHours; i++)
            {
                TimeSpan hourStart = cursor.TimeOfDay;
                if (IsPeak(hourStart)) peakHours++;
                else nonPeakHours++;
                cursor = cursor.AddHours(1);
            }

            double peakRate = type switch
            {
                VehicleType.CAR => 30.0,
                VehicleType.BIKE => 15.0,
                VehicleType.TRUCK => 50.0,
                _ => 0.0
            };

            double nonPeakRate = type switch
            {
                VehicleType.CAR => 20.0,
                VehicleType.BIKE => 10.0,
                VehicleType.TRUCK => 30.0,
                _ => 0.0
            };

            return peakHours * peakRate + nonPeakHours * nonPeakRate;
        }
    }
}
