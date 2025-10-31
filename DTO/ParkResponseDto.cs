namespace ParkingLotApp.DTO
{
    public class ParkResponseDto
    {
        public string TicketId { get; set; }
        public string FloorId { get; set; }
        public string SpotId { get; set; }
        public DateTime EntryTime { get; set; }
    }
}
