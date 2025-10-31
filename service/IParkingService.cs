using ParkingLotApp.DTO;

namespace ParkingLotApp.service
{
    public interface IParkingService
    {
        ParkResponseDto ParkVehicle(ParkRequestDto request);
        UnparkResponseDto UnparkVehicle(UnparkRequestDto request);
        FloorResponseDto AddFloor(FloorRequestDto request);
        SpotResponseDto AddSpot(SpotRequestDto request);
        IEnumerable<FloorStatusDto> GetStatus();
    }
}
