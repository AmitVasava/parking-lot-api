using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.DTO
{
    public class ParkRequestDto
    {
        public string LicensePlate { get; set; }
        public VehicleType VehicleType { get; set; }
        public DateTime EntryTime { get; set; }
    }
}
