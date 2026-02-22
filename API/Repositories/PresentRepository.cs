using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class PresentRepository : IpresentRepository
    {
        private readonly ApplicationDbContext _context;

        public PresentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddPictureUrl(int presentId, string pictureUrl)
        {
            var present = await GetPresentById(presentId);

            if (present == null)
            {
                throw new Exception("Present not found");
            }
            present.PictureUrl = pictureUrl;
            await _context.SaveChangesAsync();
        }

        public async Task AddPresent(Present present)
        {
            await _context.Presents.AddAsync(present);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePresent(int id)
        {
            var present = await GetPresentById(id);
            if (present != null)
            {
                bool hasPurchases = await _context.Purchases.AnyAsync(p => p.PresentId == id);

                if (hasPurchases)
                {
                    throw new Exception("לא ניתן למחוק מוצר זה, הוא כבר נמצא בשימוש");
                }
                _context.Presents.Remove(present);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Present>> GetAllPresents()
        {
            // תיקון: שליפה פשוטה כדי למנוע שגיאת קומפילציה של יצירת Entity בתוך שאילתה
            return await _context.Presents.ToListAsync();
        }

        public async Task<Donor?> GetDonorOfPresent(string presentName)
        {
            var query = from p in _context.Presents
                        join d in _context.Donors on p.DonorId equals d.Id
                        where p.Name == presentName
                        select d;

            return await query.FirstOrDefaultAsync();
        }

        public async Task<Present?> GetPresentByAmount(int amount)
        {
            return await _context.Presents.FirstOrDefaultAsync(p => p.PurchacesAmount == amount);
        }

        public async Task<Present?> GetPresentByDonor(string donorName)
        {
            var donor = await _context.Donors.FirstOrDefaultAsync(d => d.FirstName == donorName);
            if (donor == null)
            {
                throw new Exception("Donor not found");
            }
            return await _context.Presents.FirstOrDefaultAsync(p => p.DonorId == donor.Id);
        }

        public async Task<Present?> GetPresentById(int id)
        {
            return await _context.Presents.FindAsync(id);
        }

        public async Task<Present?> GetPresentByName(string name)
        {
            return await _context.Presents.FirstOrDefaultAsync(p => p.Name == name);
        }

        public async Task<int?> GetPresentPrice(int id)
        {
            var present = await _context.Presents.FindAsync(id);
            if (present == null)
            {
                return null;
            }
            return present.Price;
        }

        public async Task<List<Present>> GetPresentsSortedByPopularity()
        {
            return await _context.Presents.OrderByDescending(p => p.PurchacesAmount).ToListAsync();
        }

        public async Task UpdatePresent(Present present)
        {
            _context.Presents.Update(present);
            await _context.SaveChangesAsync();
        }

        // פונקציית עזר לבדיקה בסרביס
        public async Task<bool> HasPurchases(int presentId)
        {
            return await _context.Purchases.AnyAsync(p => p.PresentId == presentId);
        }
    }
}