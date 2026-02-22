using API.Models;

namespace API.Interfaces
{
    public interface IpurchaseRepository
    {
        Task<List<Person>> GetBuyersOfPresent(int presentId);
        Task<List<Present>> GetSortPresentByPrice();
        Task<List<Present>> GetSortPresentByPopular();
        Task<List<Purchase>> GetPurchasesOfPresent(int presentId);
        Task AddPurchase(int personId, int basketId);
        Task<List<Person?>> GetAllPurchasers();
    }
}
