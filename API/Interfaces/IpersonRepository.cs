using API.Models;

namespace API.Interfaces
{
    public interface IpersonRepository
    {
        Task<List<Person>> GetAllPeople();
        Task<Person> GetPersonById(int id);
        Task AddPerson(Person person);
        Task UpdatePerson(Person person);
        Task DeletePerson(int id);
        Task<Person?> GetUserByUsernameAsync(string username);
    }
}
