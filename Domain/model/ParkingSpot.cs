using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class ParkingSpot
    {
        public string Id { get; }
        public VehicleType AllowedType { get; }

        private int _occupied = 0; // 0 = false, 1 = true

        public ParkingSpot(string id, VehicleType allowedType)
        {
            Id = id;
            AllowedType = allowedType;
        }

        // Thread-safe attempt to occupy the spot
        public bool TryOccupy()
        {
            return Interlocked.CompareExchange(ref _occupied, 1, 0) == 0;
        }

        public void Vacate()
        {
            Interlocked.Exchange(ref _occupied, 0);
        }

        public bool IsOccupied()
        {
            return _occupied == 1;
        }
    }
}
