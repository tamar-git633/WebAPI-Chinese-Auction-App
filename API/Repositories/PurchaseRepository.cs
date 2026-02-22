using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Repositories
{
    public class PurchaseRepository : IpurchaseRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddPurchase(int personId, int basketId)
        {
            var basket = await _context.Baskets
                .Include(b => b.Presents)
                .FirstOrDefaultAsync(b => b.Id == basketId && b.PersonId == personId);

            if (basket == null)
            {
                throw new Exception("Basket not found");
            }

            foreach (var item in basket.Presents)
            {
                var presentToUpdate = await _context.Presents.FindAsync(item.PresentId);

                for (int i = 0; i < item.Quantity; i++)
                {
                    var purchase = new Purchase
                    {
                        PersonId = personId,
                        PresentId = item.PresentId,
                        PurchaseDate = DateTime.UtcNow
                    };
                    await _context.Purchases.AddAsync(purchase);

                    if (presentToUpdate != null)
                    {
                        presentToUpdate.PurchacesAmount += 1;
                    }
                }
            }

            basket.Presents.Clear();
            await _context.SaveChangesAsync();
        }

        public async Task<List<Person?>> GetBuyersOfPresent(int presentId)
        {
            var query = _context.Purchases
                .Where(p => p.PresentId == presentId) // תיקון: שימוש ב-ID ישיר
                .Select(p => p.Person)
                .Distinct();

            return await query.ToListAsync();
        }

        public async Task<List<Purchase>> GetPurchasesOfPresent(int presentId)
        {
            return await _context.Purchases
                .Include(p => p.Person)
                .Include(p => p.Present)
                .Where(p => p.PresentId == presentId)
                .ToListAsync();
        }

        public async Task<List<Present>> GetSortPresentByPopular()
        {
            return await _context.Presents
                .OrderByDescending(p => p.PurchacesAmount)
                .ToListAsync();
        }

        public async Task<List<Present>> GetSortPresentByPrice()
        {
            return await _context.Presents
                .OrderBy(p => p.Price)
                .ToListAsync();
        }

        public async Task<List<Person?>> GetAllPurchasers()
        {
            return await _context.Purchases
                .Include(p => p.Person)
                .Select(p => p.Person)
                .Where(person => person != null)
                .Distinct()
                .ToListAsync();
        }
    }
}