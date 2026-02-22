using Microsoft.AspNetCore.Mvc;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using API.Repositories;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController : ControllerBase
    {
        private readonly IbasketService _basketService;
        private readonly ILogger<BasketController> _logger;
        public BasketController(IbasketService basketService, ILogger<BasketController> logger)
        {
            _basketService = basketService;
            _logger = logger;
        }

        [HttpPost]
        [Route("addToBasket")]
        [Authorize]
        public async Task<ActionResult> AddToBasket(int personId, int presentId)
        {
            _logger.LogInformation("Adding present {PresentId} to basket for person {PersonId}", presentId, personId);
            await _basketService.AddToBasket(personId, presentId);
            return Ok();
        }

        [HttpDelete]
        [Route("removeFromBasket")]
        [Authorize]
        public async Task<ActionResult> RemoveFromBasket(int personId, int presentId)
        {
            _logger.LogInformation("Removing present {PresentId} from basket for person {PersonId}", presentId, personId);
            await _basketService.RemoveFromBasket(personId, presentId);
            return Ok();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult> GetMyBasket(int personId)
        {
            _logger.LogInformation("Fetching basket for person {PersonId}", personId);
            var basketItems = await _basketService.GetMyBasket(personId);
            return Ok(basketItems);
        }

        [HttpDelete]
        [Route("clearItemCompletely")]
        [Authorize]
        public async Task<ActionResult> ClearItemCompletely(int personId, int presentId)
        {
            _logger.LogInformation("Clearing present {PresentId} completely for person {PersonId}", presentId, personId);
            await _basketService.ClearItemCompletely(personId, presentId);
            return Ok();
        }

        [HttpGet("basketId")]
        public async Task<ActionResult<int>> GetBasketId(int personId)
        {
            _logger.LogInformation("Getting basket ID for person {PersonId}", personId);
            var id = await _basketService.GetBasketIdByPersonId(personId);
            if (id == null || id == 0) return NotFound("סל לא נמצא");
            return Ok(id);
        }
    }
}