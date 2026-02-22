using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LotteryController : ControllerBase
    {
        private readonly IlotteryService _lotteryService;
        private readonly ILogger<LotteryController> _logger;

        public LotteryController(IlotteryService lotteryService, ILogger<LotteryController> logger)
        {
            _lotteryService = lotteryService;
            _logger = logger;
        }

        [HttpPost]
        [Route("MakeLottery")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> MakeLottery([FromQuery] int presentId)
        {
            _logger.LogInformation("Starting lottery process for present ID: {PresentId}", presentId);

            if (presentId <= 0)
            {
                _logger.LogWarning("Lottery attempt with invalid present ID: {PresentId}", presentId);
                return BadRequest("מזהה מתנה לא תקין");
            }

            try
            {
                var winner = await _lotteryService.MakeLottery(presentId);
                _logger.LogInformation("Lottery completed successfully for present ID: {PresentId}", presentId);
                return Ok(winner);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Critical error during lottery for present ID: {PresentId}", presentId);
                return StatusCode(500, ex.Message);
            }
        }
    }
}