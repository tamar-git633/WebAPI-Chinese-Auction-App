using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using API.DTOs;
using API.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IpersonService _personService;
        private readonly ILogger<PersonController> _logger;

        public PersonController(IpersonService personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(IEnumerable<PersonDTOs>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PersonDTOs>>> GetAll()
        {
            _logger.LogInformation("Request to get all people.");
            var people = await _personService.GetAllPeople();
            return Ok(people);
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PersonDTOs>> GetById(int id)
        {
            _logger.LogInformation("Request to get person by ID: {Id}", id);
            var person = await _personService.GetPersonById(id);
            if (person == null)
            {
                _logger.LogWarning("Person with ID: {Id} not found.", id);
                return NotFound();
            }
            return Ok(person);
        }

        [HttpPost]
        public async Task<ActionResult> Register(PersonDTOs personDto)
        {
            _logger.LogInformation("Request to register new person: {UserName}", personDto.UserName);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Registration failed due to invalid model state for: {UserName}", personDto.UserName);
                return BadRequest(ModelState);
            }
            await _personService.AddPerson(personDto);
            return CreatedAtAction(nameof(GetById), new { id = personDto.Id }, personDto);
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, PersonDTOs personDto)
        {
            _logger.LogInformation("Request to update person with ID: {Id}", id);
            await _personService.UpdatePerson(id, personDto);
            return NoContent();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            _logger.LogInformation("Request to delete person with ID: {Id}", id);
            await _personService.DeletePerson(id);
            return NoContent();
        }
    }
}