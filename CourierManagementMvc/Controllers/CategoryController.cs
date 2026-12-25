using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryController(
            CategoryRepository categoryRepository)
        {
            _categoryRepository =
                categoryRepository;
        }

        // DISPLAY ALL CATEGORIES
        public async Task<IActionResult> DisplayCategories()
        {
            var categories =
                await _categoryRepository.GetAllAsync();

            return View(categories);
        }

        // SHOW CREATE PAGE
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        // SAVE CATEGORY
        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            await _categoryRepository.AddAsync(
                category);

            return RedirectToAction(
                "DisplayCategories");
        }

        // SHOW EDIT PAGE
        [HttpGet]
        public async Task<IActionResult> EditCategory()
        {
            var category =
                await _categoryRepository.GetAllAsync();

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // UPDATE CATEGORY
        [HttpPost]
        public async Task<IActionResult> EditCategory(
            Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            await _categoryRepository.UpdateAsync(
                category);

            return RedirectToAction(
                "DisplayCategories");
        }

        // DELETE CATEGORY
        public async Task<IActionResult> DeleteCategory(
            long id)
        {
            await _categoryRepository.DeleteAsync(
                id);

            return RedirectToAction(
                "DisplayCategories");
        }
    }
}