using API.Interfaces;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Controller]
    [Route("api/[controller]")]
    public class CategoryController: ControllerBase
    {
        private readonly IcategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;
        public CategoryController(IcategoryService service,ILogger<CategoryController> logger)
        {
            _categoryService = service;
            _logger = logger;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllCategories()
        {
            _logger.LogInformation("Fetching all categories");
            var categories = await _categoryService.GetAllCategories();
            return Ok(categories);
        }
    }
}
