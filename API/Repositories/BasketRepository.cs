using Api.Dtos;
using Api.models;
using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class BasketRepository(ApplicationDbContext context) : IbasketRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task AddToBasket(int personId, int presentId)
        {
            var present = await _context.Presents.FindAsync(presentId);
            if (present == null) throw new Exception("Present not found");

            var basket = await _context.Baskets
                .Include(b => b.Presents)
                .FirstOrDefaultAsync(b => b.PersonId == personId);

            if (basket == null)
            {
                basket = new Basket
                {
                    PersonId = personId,
                    Presents = []
                };
                _context.Baskets.Add(basket);
            }

            var existingItem = basket.Presents.FirstOrDefault(i => i.PresentId == presentId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                basket.Presents.Add(new Api.models.BasketItem
                {
                    PresentId = presentId,
                    Quantity = 1
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromBasket(int personId, int presentId)
        {
            var basket = await _context.Baskets
               .Include(b => b.Presents)
               .FirstOrDefaultAsync(b => b.PersonId == personId);

            if (basket == null) return;

            var item = basket.Presents.FirstOrDefault(i => i.PresentId == presentId);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    basket.Presents.Remove(item);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<BasketItemDTOs>> GetMyBasket(int personId)
        {
            var basket = await _context.Baskets
                .Include(b => b.Presents!)
                .ThenInclude(bi => bi.Present)
                .FirstOrDefaultAsync(b => b.PersonId == personId);

            if (basket?.Presents == null)
                return [];

            return basket.Presents
                .Where(bi => bi.Present != null)
                .Select(bi => new BasketItemDTOs
                {
                    Id = bi.Present!.Id,
                    Name = bi.Present.Name,
                    Price = bi.Present.Price,
                    PictureUrl = bi.Present.PictureUrl,
                    Quantity = bi.Quantity
                })
                .ToList();
        }

        public async Task ClearItemCompletely(int personId, int presentId)
        {
            var basket = await _context.Baskets
                .Include(b => b.Presents)
                .FirstOrDefaultAsync(b => b.PersonId == personId);

            if (basket != null)
            {
                var itemsToRemove = basket.Presents
                    .Where(pi => pi.PresentId == presentId)
                    .ToList();

                if (itemsToRemove.Count > 0)
                {
                    _context.Set<Api.models.BasketItem>().RemoveRange(itemsToRemove);
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task<int?> GetBasketIdByPersonId(int personId)
        {
            var basket = await _context.Baskets
                .FirstOrDefaultAsync(b => b.PersonId == personId);
            return basket?.Id ?? 0;
        }
    }
}