using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class PersonRepository : IpersonRepository
    {
        private readonly ApplicationDbContext _context;

        public PersonRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllPeople()
        {
            return await _context.People.ToListAsync();
        }

        public async Task<Person?> GetPersonById(int id)
        {
            return await _context.People.FindAsync(id);
        }

        public async Task AddPerson(Person person)
        {
            await _context.People.AddAsync(person);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePerson(Person person)
        {
            _context.People.Update(person);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePerson(int id)
        {
            var person = await _context.People.FindAsync(id);
            if (person != null)
            {
                _context.People.Remove(person);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Person?> GetUserByUsernameAsync(string username)
        {
            return await _context.People.FirstOrDefaultAsync(p => p.UserName == username);
        }
    }
}