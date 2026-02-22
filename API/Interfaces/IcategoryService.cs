using API.DTOs;

namespace API.Interfaces
{
    public interface IcategoryService
    {
        Task<List<CategoryDTOs>> GetAllCategories();
    }
}
