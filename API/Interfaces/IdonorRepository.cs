using API.Models;

namespace API.Interfaces
{
    public interface IdonorRepository
    {
        Task<List<Donor>> GetAllDonors();
        Task<Donor> GetDonorById(int id);
        Task AddDonor(Donor donor);
        Task UpdateDonor(Donor donor);
        Task DeleteDonor(int id);
        Task<Donor?> GetDonorByEmail(string email);
        Task<Donor?> GetDonorByName(string firstName, string lastName);
        Task<Donor?> GetDonorByPresent(string present);
        Task<List<Present>> GetDonorsPresents(int id);

    }
}
