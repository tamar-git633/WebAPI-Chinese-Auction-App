using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;

namespace API.Services
{
    public class PersonService : IpersonService
    {
        private readonly IpersonRepository _personRepository;
        private readonly IAuthService _authService;
        private readonly ILogger<PersonService> _logger;

        public PersonService(IpersonRepository personRepository, IAuthService authService, ILogger<PersonService> logger)
        {
            _personRepository = personRepository;
            _authService = authService;
            _logger = logger;
        }

        public async Task<List<PersonDTOs>> GetAllPeople()
        {
            try
            {
                var people = await _personRepository.GetAllPeople();
                return people.Select(MapToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all people.");
                throw;
            }
        }

        public async Task<PersonDTOs?> GetPersonById(int id)
        {
            var person = await _personRepository.GetPersonById(id);
            if (person == null)
            {
                _logger.LogWarning("Person with ID {PersonId} not found.", id);
                return null;
            }
            return MapToResponseDto(person);
        }

        public async Task AddPerson(PersonDTOs personDto)
        {
            try
            {
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(personDto.Password);
                var person = new Person
                {
                    FirstName = personDto.FirstName,
                    LastName = personDto.LastName,
                    Email = personDto.Email,
                    Phone = personDto.Phone,
                    Password = passwordHash,
                    UserName = personDto.UserName
                };
                await _personRepository.AddPerson(person);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new person with username: {UserName}", personDto.UserName);
                throw;
            }
        }

        public async Task UpdatePerson(int id, PersonDTOs personDto)
        {
            try
            {
                var person = await _personRepository.GetPersonById(id);
                if (person == null)
                {
                    _logger.LogWarning("Update failed: Person with ID {PersonId} not found.", id);
                    return;
                }

                person.FirstName = personDto.FirstName;
                person.LastName = personDto.LastName;
                person.Email = personDto.Email;
                person.Phone = personDto.Phone;
                person.UserName = personDto.UserName;

                if (!string.IsNullOrEmpty(personDto.Password) && !personDto.Password.StartsWith("$2b$"))
                {
                    person.Password = BCrypt.Net.BCrypt.HashPassword(personDto.Password);
                }

                await _personRepository.UpdatePerson(person);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person with ID {PersonId}", id);
                throw;
            }
        }

        public async Task DeletePerson(int id)
        {
            try
            {
                await _personRepository.DeletePerson(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting person with ID {PersonId}", id);
                throw;
            }
        }

        public async Task<string?> LoginAsync(string userName, string password)
        {
            try
            {
                var person = await _personRepository.GetUserByUsernameAsync(userName);
                if (person == null)
                {
                    _logger.LogWarning("Login failed: Username {UserName} not found.", userName);
                    return null;
                }

                bool isValid = BCrypt.Net.BCrypt.Verify(password, person.Password);
                if (!isValid)
                {
                    _logger.LogWarning("Login failed: Invalid password for user {UserName}.", userName);
                    return null;
                }

                return _authService.GenerateToken(person);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during LoginAsync for user {UserName}", userName);
                throw;
            }
        }

        private static PersonDTOs MapToResponseDto(Person person)
        {
            return new PersonDTOs
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Email = person.Email,
                Phone = person.Phone,
                Password = person.Password,
                UserName = person.UserName
            };
        }
    }
}