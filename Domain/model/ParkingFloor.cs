using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class ParkingFloor
    {
        public string Id { get; }
        private readonly Dictionary<string, ParkingSpot> _spots = new();

        public IReadOnlyDictionary<string, ParkingSpot> Spots => _spots;

        public ParkingFloor(string id)
        {
            Id = id;
        }

        public void AddSpot(ParkingSpot spot)
        {
            _spots[spot.Id] = spot;
        }

        public ParkingSpot FindAvailableSpot(VehicleType vehicleType)
        {
            foreach (var spot in _spots.Values)
            {
                if (spot.AllowedType == vehicleType && spot.TryOccupy())
                {
                    return spot;
                }
            }
            return null;
        }
    }
}
