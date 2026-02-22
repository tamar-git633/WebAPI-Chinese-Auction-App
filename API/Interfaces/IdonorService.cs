using API.DTOs;
using API.Models;

namespace API.Interfaces
{
    public interface IdonorService
    {
        Task<List<DonorDTOs>> GetAllDonors();
        Task UpdateDonor(int id, DonorDTOs donorDto);
        Task<DonorDTOs> GetDonorById(int id);
        Task AddDonor(DonorDTOs donorDto);
        Task DeleteDonor(int id);
        Task<DonorDTOs?> GetDonorByEmail(string email);
        Task<DonorDTOs?> GetDonorByFullName(string firstName, string lastName);
        Task<DonorDTOs?> GetDonorByPresent(string presentName);
        Task<List<PresentDTOs>> GetDonorsPresents(int id);
    }
}
