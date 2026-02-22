using API.Interfaces;
using API.Models;
using API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly IpurchaseService _purchaseService;
        private readonly ILogger<PurchaseController> _logger;

        public PurchaseController(IpurchaseService purchaseService, ILogger<PurchaseController> logger)
        {
            _purchaseService = purchaseService;
            _logger = logger;
        }

        [HttpGet("buyers/{presentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetBuyersOfPresent(int presentId)
        {
            _logger.LogInformation("Fetching buyers for present ID: {PresentId}", presentId);
            var buyers = await _purchaseService.GetBuyersOfPresent(presentId);
            return Ok(buyers);
        }

        [HttpGet("purchases/{presentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetPurchasesOfPresent(int presentId)
        {
            _logger.LogInformation("Fetching purchase records for present ID: {PresentId}", presentId);
            var purchases = await _purchaseService.GetPurchasesOfPresent(presentId);
            return Ok(purchases);
        }

        [HttpGet("sort/popular")]
        public async Task<ActionResult> GetSortPresentByPopular()
        {
            _logger.LogInformation("Requesting presents sorted by popularity.");
            var sortedPresents = await _purchaseService.GetSortPresentByPopular();
            return Ok(sortedPresents);
        }

        [HttpGet("sort/price")]
        public async Task<ActionResult> GetSortPresentByPrice()
        {
            _logger.LogInformation("Requesting presents sorted by price.");
            var sortedPresents = await _purchaseService.GetSortPresentByPrice();
            return Ok(sortedPresents);
        }

        [HttpPost("addPurchase/{personId}/{basketId}")]
        [Authorize]
        public async Task<IActionResult> AddPurchase(int personId, int basketId)
        {
            _logger.LogInformation("Adding purchase for Person: {PersonId}, Basket: {BasketId}", personId, basketId);
            await _purchaseService.AddPurchase(personId, basketId);
            return Ok();
        }

        [HttpGet("all-purchasers")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Person>>> GetPurchasers()
        {
            _logger.LogInformation("Fetching all purchasers in the system.");
            var purchasers = await _purchaseService.GetAllPurchasers();

            if (purchasers == null || !purchasers.Any())
            {
                _logger.LogWarning("No purchasers found during fetch.");
                return NotFound();
            }

            return Ok(purchasers);
        }
    }
}