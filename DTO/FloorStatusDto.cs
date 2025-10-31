namespace ParkingLotApp.DTO
{
    public class FloorStatusDto
    {
        public string FloorId { get; set; }
        public List<SpotStatusDto> Spots { get; set; } = new();
    }
}
