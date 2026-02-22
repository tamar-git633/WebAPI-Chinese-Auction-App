using API.Interfaces;
using API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DonorController : ControllerBase
    {
        private readonly IdonorService _donorService;
        private readonly ILogger<DonorController> _logger;
        public DonorController(IdonorService donorService, ILogger<DonorController> logger)
        {
            _donorService = donorService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all donors");
            var donors = await _donorService.GetAllDonors();
            return Ok(donors);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Fetching donor with ID: {DonorId}", id);
            var donor = await _donorService.GetDonorById(id);
            if (donor == null)
            {
                _logger.LogWarning("Donor with ID: {DonorId} not found", id);
                return NotFound();
            }
            return Ok(donor);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDonor([FromBody] DTOs.DonorDTOs donorDto)
        {
            _logger.LogInformation("Adding a new donor: {DonorName}", donorDto.FirstName);
            await _donorService.AddDonor(donorDto);
            return CreatedAtAction(nameof(GetById), new { id = donorDto.Id }, donorDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDonor(int id, [FromBody] DTOs.DonorDTOs donorDto)
        {
            _logger.LogInformation("Updating donor with ID: {DonorId}", id);
            await _donorService.UpdateDonor(id, donorDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            _logger.LogInformation("Deleting donor with ID: {DonorId}", id);
            await _donorService.DeleteDonor(id);
            return NoContent();
        }

        [HttpGet("email/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDonorByEmail(string email)
        {
            _logger.LogInformation("Fetching donor by email: {Email}", email);
            var donor = await _donorService.GetDonorByEmail(email);
            if (donor == null)
            {
                _logger.LogWarning("Donor with email {Email} not found", email);
                return NotFound();
            }
            return Ok(donor);
        }

        [HttpGet("fullName/{fullName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDonorByFullName(string fullName)
        {
            _logger.LogInformation("Fetching donor by full name: {FullName}", fullName);
            var names = fullName.Split(' ');
            if (names.Length != 2)
            {
                _logger.LogWarning("Invalid full name format: {FullName}", fullName);
                return BadRequest("Full name must include first and last name.");
            }
            var donor = await _donorService.GetDonorByFullName(names[0], names[1]);
            if (donor == null)
            {
                _logger.LogWarning("Donor with name {FullName} not found", fullName);
                return NotFound();
            }
            return Ok(donor);
        }

        [HttpGet("present/{presentName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDonorByPresent(string presentName)
        {
            _logger.LogInformation("Fetching donor for present: {PresentName}", presentName);
            var donor = await _donorService.GetDonorByPresent(presentName);
            if (donor == null)
            {
                _logger.LogWarning("Donor for present {PresentName} not found", presentName);
                return NotFound();
            }
            return Ok(donor);
        }

        [HttpGet("{id}/presents")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDonorsPresents(int id)
        {
            _logger.LogInformation("Fetching presents for donor ID: {DonorId}", id);
            var presents = await _donorService.GetDonorsPresents(id);
            return Ok(presents);
        }
    }
}