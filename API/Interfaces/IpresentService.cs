using API.DTOs;
using API.Models;

namespace API.Interfaces
{
    public interface IpresentService
    {
       Task<List<PresentDTOs>> GetAllPresents();
        Task<PresentDTOs> GetPresentById(int id);
        Task AddPresent(PresentDTOs presentDto);
        Task UpdatePresent(int id, PresentDTOs presentDto);
        Task DeletePresent(int id);
        Task<PresentDTOs> GetPresentByName(string presentName);
        Task<DonorDTOs?> GetDonorOfPresent(string presentName);
        Task<PresentDTOs?> GetPresentByDonor(string donorName);
        Task<PresentDTOs?> GetPresentByAmount(int amount);
        Task<int?> GetPresentPrice(int id);
        Task AddPictureUrl(int presentId, string pictureUrl);
        Task<List<PresentDTOs>> GetPresentsSortedByPopularity();
    }
}
