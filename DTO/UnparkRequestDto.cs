using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.DTO
{
    public class UnparkRequestDto
    {
        public string TicketId { get; set; }
        public DateTime ExitTime { get; set; }
        public PaymentMode PaymentMode { get; set; }
    }
}
