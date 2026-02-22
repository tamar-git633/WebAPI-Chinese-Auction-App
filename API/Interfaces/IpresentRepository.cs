using API.Models;

namespace API.Interfaces
{
    public interface IpresentRepository
    {
        Task<List<Present>> GetAllPresents();
        Task<Present?> GetPresentById(int id);
        Task AddPresent(Present present);
        Task UpdatePresent(Present present);
        Task DeletePresent(int id);
        Task<Donor?> GetDonorOfPresent(string presentName);
        Task<Present?> GetPresentByName(String name);
        Task<Present?> GetPresentByDonor(String donorName);
        Task<Present?> GetPresentByAmount(int amount);
        Task<int?> GetPresentPrice(int id);
        Task AddPictureUrl(int presentId, string pictureUrl);
        Task<List<Present>> GetPresentsSortedByPopularity();
    }
}
