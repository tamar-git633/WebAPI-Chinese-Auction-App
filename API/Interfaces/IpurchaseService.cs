using API.DTOs;
using API.Models;

namespace API.Interfaces
{
    public interface IpurchaseService
    {
        Task<List<PersonDTOs?>> GetBuyersOfPresent(int presentId);
        Task<List<PresentDTOs>> GetSortPresentByPrice();
        Task<List<PresentDTOs>> GetSortPresentByPopular();
        Task<List<PurchaseDTOs>> GetPurchasesOfPresent(int presentId);
        Task AddPurchase(int personId, int basketId);
        Task<List<PersonDTOs>> GetAllPurchasers();

    }
}
