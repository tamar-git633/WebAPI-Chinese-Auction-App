using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class LotteryRepository : IlotteryRepository
    {
        private readonly ApplicationDbContext _context;

        public LotteryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Present?> GetPresentById(int presentId)
        {
            return await _context.Presents.FirstOrDefaultAsync(p => p.Id == presentId);
        }

        public async Task<List<Person>> GetParticipantsByPresentId(int presentId)
        {
            return await _context.Purchases
                .Where(p => p.PresentId == presentId)
                .Include(p => p.Person)
                .Where(p => p.Person != null)
                .Select(p => p.Person!)
                .ToListAsync();
        }

        public async Task UpdatePresentWinner(int presentId, int winnerId)
        {
            var present = await _context.Presents.FindAsync(presentId);
            if (present != null)
            {
                present.WinnerId = winnerId;
                _context.Presents.Update(present);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Person> MakeLottery(int presentId)
        {
            var participants = await GetParticipantsByPresentId(presentId);
            if (participants == null || !participants.Any()) return null!;

            var random = new Random();
            return participants[random.Next(participants.Count)];
        }
    }
}