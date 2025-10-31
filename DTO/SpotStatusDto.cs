using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.DTO
{
    public class SpotStatusDto
    {
        public string SpotId { get; set; }
        public VehicleType AllowedType { get; set; }
        public bool IsOccupied { get; set; }
    }
}
