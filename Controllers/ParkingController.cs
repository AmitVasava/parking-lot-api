using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ParkingLotApp.DTO;
using ParkingLotApp.service;

namespace ParkingLotApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingController : ControllerBase
    {
        private readonly IParkingService _parkingService;
        public ParkingController(IParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        [HttpPost("park")]
        public ActionResult<ParkResponseDto> Park([FromBody] ParkRequestDto request)
        {
            var result = _parkingService.ParkVehicle(request);
            if (result == null) return BadRequest(new { message = "No spot available" });
            return Ok(result);
        }

        [HttpPost("unpark")]
        public ActionResult<UnparkResponseDto> Unpark([FromBody] UnparkRequestDto request)
        {
            var result = _parkingService.UnparkVehicle(request);
            if (result == null) return BadRequest(new { message = "Unpark failed" });
            return Ok(result);
        }

        [HttpPost("floor")]
        public ActionResult<FloorResponseDto> AddFloor([FromBody] FloorRequestDto request)
        {
            var result = _parkingService.AddFloor(request);
            return Ok(result);
        }

        [HttpPost("spot")]
        public ActionResult<SpotResponseDto> AddSpot([FromBody] SpotRequestDto request)
        {
            var result = _parkingService.AddSpot(request);
            return Ok(result);
        }

        [HttpGet("status")]
        public ActionResult<IEnumerable<FloorStatusDto>> Status()
        {
            var status = _parkingService.GetStatus();
            return Ok(status);
        }
    }
}
