using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;

namespace API.Services
{
    public class CategoryService : IcategoryService
    {
        private readonly IcategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(IcategoryRepository repository, ILogger<CategoryService> logger)
        {
            _categoryRepository = repository;
            _logger = logger;
        }

        public async Task<List<CategoryDTOs>> GetAllCategories()
        {
            try
            {
                _logger.LogInformation("Fetching all categories and mapping to DTOs");

                var categories = await _categoryRepository.GetAllCategories();

                if (categories == null)
                {
                    _logger.LogWarning("No categories found in the database");
                    return new List<CategoryDTOs>();
                }

                return categories.Select(c => new CategoryDTOs
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching categories");
                throw;
            }
        }
    }
}