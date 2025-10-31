namespace ParkingLotApp.DTO
{
    public class SpotRequestDto
    {
        public string FloorId { get; set; } = string.Empty;
        public string SpotId { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty; // or use enum if handled globally
    }
}
