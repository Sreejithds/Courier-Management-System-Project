using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class BranchManagerController : Controller
    {
        private readonly EpodRepository _epodRepository;

        public BranchManagerController(
            EpodRepository epodRepository)
        {
            _epodRepository =
                epodRepository;
        }

        public IActionResult BranchManagerDashboard()
        {
            return View();
        }

        public async Task<IActionResult> ViewProofs()
        {
            long branchId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "BranchId"));

            var proofs =
                await _epodRepository
                    .GetByBranchAsync(
                        branchId);

            return View(proofs);
        }
    }
}