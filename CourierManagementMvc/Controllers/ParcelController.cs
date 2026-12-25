using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class ParcelController : Controller
    {
        private readonly ParcelRepository _parcelRepository;
        private readonly UserRepository _userRepository;
        private readonly ParcelEventRepository _parcelEventRepository;

        public ParcelController(
            ParcelRepository parcelRepository,
            UserRepository userRepository,
            ParcelEventRepository parcelEventRepository)
        {
            _parcelRepository = parcelRepository;
            _userRepository = userRepository;
            _parcelEventRepository = parcelEventRepository;
        }

        // =========================================
        // ADMIN
        // =========================================

        public async Task<IActionResult> DisplayParcels()
        {
            var parcels =
                await _parcelRepository.GetAllAsync();

            return View(parcels);
        }

        [HttpGet]
        public IActionResult SearchParcel()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SearchParcel(
    long parcelId)
        {
            var parcel =
                await _parcelRepository
                    .GetByIdAsync(parcelId);

            return View(parcel);
        }

        public async Task<IActionResult> ParcelReports()
        {
            var parcels =
                await _parcelRepository
                    .GetAllAsync();

            return View(parcels);
        }

        // =========================================
        // BRANCH MANAGER
        // =========================================
        [HttpGet]
        public IActionResult CreateParcel()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateParcel(
    Parcel parcel)
        {
            await _parcelRepository.AddAsync(
                parcel);

            var latestParcel =
                (await _parcelRepository.GetAllAsync())
                .OrderByDescending(x => x.Parcel_Id)
                .FirstOrDefault();

            await _parcelEventRepository.AddEventAsync(
                new ParcelEvent
                {
                    Parcel_Id = latestParcel.Parcel_Id,
                    Status = "booked",
                    Changed_By_Id = Convert.ToInt64(
                        HttpContext.Session.GetString("UserId")),
                    Note = "Parcel created by admin"
                });

            TempData["Message"] =
                "Parcel inserted successfully.";

            return RedirectToAction(
                "CreateParcel");
        }

        // VIEW BRANCH PARCELS

        public async Task<IActionResult> ViewBranchParcels()
        {
            long branchId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "BranchId"));

            var parcels =
                await _parcelRepository
                    .GetByBranchAsync(branchId);

            return View(parcels);
        }

        // =========================================
        // ASSIGN AGENT
        // =========================================

        [HttpGet]
        public async Task<IActionResult> AssignAgent()
        {
            long branchId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "BranchId"));

            ViewBag.Parcels =
                await _parcelRepository
                    .GetUnassignedParcelsByBranchAsync(
                        branchId);

            ViewBag.Agents =
                await _userRepository
                    .GetAgentsByBranchAsync(
                        branchId);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignAgent(
    long parcelId,
    long agentId)
        {
            await _parcelRepository
                .AssignAgentAsync(
                    parcelId,
                    agentId);

            await _parcelEventRepository
                .AddEventAsync(
                    new ParcelEvent
                    {
                        Parcel_Id = parcelId,
                        Status = "assigned",
                        Changed_By_Id =
                            Convert.ToInt64(
                                HttpContext.Session.GetString(
                                    "UserId")),
                        Note = $"Assigned to agent {agentId}"
                    });

            TempData["Message"] =
                "Agent assigned successfully.";

            return RedirectToAction(
                "AssignAgent");
        }

        // =========================================
        // UPDATE PARCEL DETAILS BM
        // =========================================

        [HttpGet]
        public async Task<IActionResult> UpdateParcelDetails()
        {
            long branchId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "BranchId"));

            var parcels =
                await _parcelRepository
                    .GetByBranchAsync(
                        branchId);

            return View(parcels);
        }

        [HttpPost]
        public async Task<IActionResult> EditParcel(
    Parcel parcel)
        {
            await _parcelRepository
                .UpdateAsync(parcel);

            TempData["Message"] =
                "Parcel updated successfully.";

            return RedirectToAction(
                "UpdateParcelDetails");
        }

        public async Task<IActionResult> DeleteParcel(
    long id)
        {
            await _parcelRepository
                .DeleteAsync(id);

            TempData["Message"] =
                "Parcel deleted successfully.";

            return RedirectToAction(
                "UpdateParcelDetails");
        }

        // =========================================
        // MARK PICKUP Bm
        // =========================================
        [HttpGet]
        public async Task<IActionResult> MarkPickup()
        {
            long branchId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "BranchId"));

            var parcels =
                (await _parcelRepository
                    .GetByBranchAsync(
                        branchId))
                .Where(p =>
                    p.Assigned_Agent_Id != null &&
                    p.Status == "booked")
                .ToList();

            return View(parcels);
        }


        [HttpPost]
        public async Task<IActionResult> MarkPickup(
    long parcelId)
        {
            await _parcelRepository
                .MarkPickupAsync(
                    parcelId);

            await _parcelEventRepository
                .AddEventAsync(
                    new ParcelEvent
                    {
                        Parcel_Id = parcelId,
                        Status = "picked_up",
                        Changed_By_Id =
                            Convert.ToInt64(
                                HttpContext.Session.GetString(
                                    "UserId")),
                        Note = "Parcel Picked Up"
                    });

            TempData["Message"] =
                "Parcel marked as picked up.";

            return RedirectToAction(
                "MarkPickup");
        }

        [HttpGet]
        public IActionResult ViewParcelEvents()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ViewParcelEvents(
    long parcelId)
        {
            var events =
                await _parcelEventRepository
                    .GetByParcelAsync(
                        parcelId);

            return View(events);
        }


    }
}