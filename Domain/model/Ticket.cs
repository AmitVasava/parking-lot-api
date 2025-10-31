using ParkingLotApp.Domain.enums;

namespace ParkingLotApp.Domain.model
{
    public class Ticket
    {
        public string TicketId { get; internal set; }
        public DateTime EntryTime { get; internal set; }
        public Vehicle Vehicle { get; internal set; }
        public string FloorId { get; internal set; }
        public string SpotId { get; internal set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.PENDING;
    }
}
