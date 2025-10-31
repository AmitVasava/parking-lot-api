namespace ParkingLotApp.DTO
{
    public class UnparkResponseDto
    {
        public string TicketId { get; set; }
        public double Amount { get; set; }    // optional: map from Receipt if you have one
        public string Status { get; set; }    // e.g. "Paid", "Failed"
    }
}
