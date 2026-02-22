using API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using API.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks.Dataflow;
using API.Repositories;
using API.Models;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PresentController : ControllerBase
    {
        private readonly IpresentService _presentService;
        private readonly ILogger<PresentController> _logger;

        public PresentController(IpresentService presentService, ILogger<PresentController> logger)
        {
            _presentService = presentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PresentDTOs>>> GetAllPresents()
        {
            _logger.LogInformation("Fetching all presents from the system.");
            var presents = await _presentService.GetAllPresents();
            return Ok(presents);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PresentDTOs>> GetById(int id)
        {
            _logger.LogInformation("Fetching present with ID: {PresentId}", id);
            var present = await _presentService.GetPresentById(id);
            if (present == null)
            {
                _logger.LogWarning("Present with ID: {PresentId} was not found.", id);
                return NotFound();
            }
            return Ok(present);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AddPresent([FromBody] PresentDTOs presentDto)
        {
            _logger.LogInformation("Adding a new present: {PresentName}", presentDto.Name);
            await _presentService.AddPresent(presentDto);
            return CreatedAtAction(nameof(GetById), new { id = presentDto.Id }, presentDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeletePresent(int id)
        {
            _logger.LogInformation("Request to delete present with ID: {PresentId}", id);
            var existingPresent = await _presentService.GetPresentById(id);
            if (existingPresent == null)
            {
                _logger.LogWarning("Delete failed: Present with ID {PresentId} not found.", id);
                return NotFound();
            }
            await _presentService.DeletePresent(id);
            return NoContent();
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdatePresent(int id, [FromBody] PresentDTOs presentDto)
        {
            _logger.LogInformation("Updating present with ID: {PresentId}", id);
            await _presentService.UpdatePresent(id, presentDto);
            return NoContent();
        }

        [HttpGet("name/{presentName}")]
        public async Task<ActionResult<PresentDTOs>> GetPresentByName(string presentName)
        {
            _logger.LogInformation("Fetching present by name: {PresentName}", presentName);
            var present = await _presentService.GetPresentByName(presentName);
            if (present == null)
            {
                _logger.LogWarning("Present with name '{PresentName}' not found.", presentName);
                return NotFound();
            }
            return Ok(present);
        }

        [HttpGet("donor-of/{presentName}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DonorDTOs?>> GetDonorOfPresent(string presentName)
        {
            _logger.LogInformation("Fetching donor for present: {PresentName}", presentName);
            var donor = await _presentService.GetDonorOfPresent(presentName);
            if (donor == null)
            {
                _logger.LogWarning("Donor not found for present: {PresentName}", presentName);
                return NotFound();
            }
            return Ok(donor);
        }

        [HttpGet("by-donor/{donorName}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PresentDTOs?>> GetPresentByDonor(string donorName)
        {
            _logger.LogInformation("Fetching presents by donor: {DonorName}", donorName);
            var present = await _presentService.GetPresentByDonor(donorName);
            if (present == null)
            {
                _logger.LogWarning("No presents found for donor: {DonorName}", donorName);
                return NotFound();
            }
            return Ok(present);
        }

        [HttpGet("by-amount/{amount}")]
        public async Task<ActionResult<PresentDTOs?>> GetPresentByAmount(int amount)
        {
            _logger.LogInformation("Fetching presents with amount: {Amount}", amount);
            var present = await _presentService.GetPresentByAmount(amount);
            if (present == null)
            {
                _logger.LogWarning("No presents found with amount: {Amount}", amount);
                return NotFound();
            }
            return Ok(present);
        }

        [HttpGet("price/{id}")]
        public async Task<ActionResult<int?>> GetPresentPrice(int id)
        {
            _logger.LogInformation("Fetching price for present ID: {PresentId}", id);
            var price = await _presentService.GetPresentPrice(id);
            if (price == null)
            {
                _logger.LogWarning("Price not found for present ID: {PresentId}", id);
                return NotFound();
            }
            return Ok(price);
        }

        [HttpPost("add-picture/{presentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AddPictureUrl(int presentId, string pictureUrl)
        {
            _logger.LogInformation("Adding picture URL to present ID: {PresentId}", presentId);
            await _presentService.AddPictureUrl(presentId, pictureUrl);
            return NoContent();
        }

        [HttpGet("sort/popularity")]
        public async Task<ActionResult<IEnumerable<Present>>> GetPresentsSortedByPopularity()
        {
            _logger.LogInformation("Fetching presents sorted by popularity.");
            var presents = await _presentService.GetAllPresents();
            return Ok(presents.OrderByDescending(p => p.PurchacesAmount).ToList());
        }
    }
}