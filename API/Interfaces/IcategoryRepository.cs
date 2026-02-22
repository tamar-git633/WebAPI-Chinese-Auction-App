using API.DTOs;
using API.Models;

namespace API.Interfaces
{
    public interface IcategoryRepository
    {
        Task<List<Category>> GetAllCategories();
    }
}
