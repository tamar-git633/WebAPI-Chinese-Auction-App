using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class DonorRepository(ApplicationDbContext context) : IdonorRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<Donor>> GetAllDonors()
        {
            return await _context.Donors.ToListAsync();
        }

        public async Task<Donor?> GetDonorById(int id)
        {
            return await _context.Donors.FindAsync(id);
        }

        public async Task AddDonor(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDonor(Donor donor)
        {
            _context.Donors.Update(donor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDonor(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Donor?> GetDonorByEmail(string email)
        {
            return await _context.Donors.FirstOrDefaultAsync(d => d.Email == email);
        }

        public async Task<Donor?> GetDonorByName(string firstName, string lastName)
        {
            return await _context.Donors.FirstOrDefaultAsync(d => d.FirstName == firstName && d.LastName == lastName);
        }

        public async Task<Donor?> GetDonorByPresent(string presentName)
        {
            return await _context.Donors
                .Include(d => d.Presents)
                .FirstOrDefaultAsync(d => d.Presents.Any(p => p.Name == presentName));
        }

        public async Task<List<Present>> GetDonorsPresents(int id)
        {
            var donor = await _context.Donors
                .Include(d => d.Presents)
                .FirstOrDefaultAsync(d => d.Id == id);
            return donor?.Presents?.ToList() ?? new List<Present>();
        }
    }
}