using API.DTOs;

namespace API.Interfaces
{
        public interface IpersonService
        {
            Task<List<PersonDTOs>> GetAllPeople();
            Task UpdatePerson(int id, PersonDTOs personDto);
            Task<PersonDTOs> GetPersonById(int id);
            Task AddPerson(PersonDTOs personDto);
            Task DeletePerson(int id);
        Task<string> LoginAsync(string username, string password);
        }
}

