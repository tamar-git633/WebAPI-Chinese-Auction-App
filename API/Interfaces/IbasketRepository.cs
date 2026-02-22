using Api.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface IbasketRepository
    {
        Task AddToBasket(int personId, int presentId);
        Task RemoveFromBasket(int personId, int presentId);
        Task<List<BasketItemDTOs>> GetMyBasket(int personId);
        Task ClearItemCompletely(int personId, int presentId);
        Task<int?> GetBasketIdByPersonId(int personId);
    }
}
