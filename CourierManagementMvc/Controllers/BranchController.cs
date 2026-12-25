using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class BranchController : Controller
    {
        private readonly BranchRepository _branchRepository;

        public BranchController(
            BranchRepository branchRepository)
        {
            _branchRepository =
                branchRepository;
        }

        // DISPLAY BRANCHES
        public async Task<IActionResult> DisplayBranches()
        {
            var branches =
                await _branchRepository.GetAllAsync();

            return View(branches);
        }

        // SHOW CREATE PAGE
        [HttpGet]
        public IActionResult CreateBranches()
        {
            return View();
        }

        // SAVE BRANCH
        [HttpPost]
        public async Task<IActionResult> CreateBranches(
            Branch branch)
        {
            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            await _branchRepository.AddAsync(
                branch);

            return RedirectToAction(
                "DisplayBranches");
        }

        // UPDATE BRANCH
        [HttpPost]
        public async Task<IActionResult> EditBranch(
            Branch branch)
        {
            await _branchRepository.UpdateAsync(
                branch);

            return RedirectToAction(
                "DisplayBranches");
        }

        // DELETE BRANCH
        public async Task<IActionResult> DeleteBranch(
            long id)
        {
            await _branchRepository.DeleteAsync(
                id);

            return RedirectToAction(
                "DisplayBranches");
        }
    }
}