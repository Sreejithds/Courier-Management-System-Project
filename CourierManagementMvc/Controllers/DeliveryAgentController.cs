using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class DeliveryAgentController : Controller
    {
        private readonly ParcelRepository _parcelRepository;
        private readonly EpodRepository _epodRepository;
        private readonly ParcelEventRepository _parcelEventRepository;

        public DeliveryAgentController(
            ParcelRepository parcelRepository, EpodRepository epodRepository, ParcelEventRepository parcelEventRepository)
        {
            _parcelRepository =
                parcelRepository;
            _epodRepository = epodRepository;
            _parcelEventRepository = parcelEventRepository;
        }

        public IActionResult DeliveryAgentDashboard()
        {
            return View();
        }



        public async Task<IActionResult> TodaysParcels()
        {
            long agentId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "UserId"));

            var parcels =
                await _parcelRepository
                    .GetTodaysParcelsAsync(
                        agentId);

            return View(parcels);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(
    long parcelId,
    string status)
        {
            await _parcelRepository.UpdateStatusAsync(
                parcelId,
                status);

            long agentId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "UserId"));

            await _parcelEventRepository.AddEventAsync(
                new ParcelEvent
                {
                    Parcel_Id = parcelId,
                    Status = status,
                    Changed_By_Id = agentId,
                    Note = $"Status changed to {status}"
                });

            return RedirectToAction(
                "TodaysParcels");
        }

        public async Task<IActionResult> DeliveryHistory()
        {
            long agentId =
                Convert.ToInt64(
                    HttpContext.Session.GetString(
                        "UserId"));

            var parcels =
                await _parcelRepository
                    .GetDeliveryHistoryAsync(
                        agentId);

            ViewBag.Proofs =
                await _epodRepository
                    .GetAllAsync();

            return View(parcels);
        }

        [HttpGet]
        public IActionResult UploadProof(
    long parcelId)
        {
            ViewBag.ParcelId =
                parcelId;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UploadProof(
    long parcelId,
    IFormFile file)
        {
            if (file != null)
            {
                string uploadsFolder =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/proofs");

                Directory.CreateDirectory(
                    uploadsFolder);

                string fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(
                        file.FileName);

                string filePath =
                    Path.Combine(
                        uploadsFolder,
                        fileName);

                using var stream =
                    new FileStream(
                        filePath,
                        FileMode.Create);

                await file.CopyToAsync(
                    stream);

                long agentId =
                    Convert.ToInt64(
                        HttpContext.Session.GetString(
                            "UserId"));

                var existingProof =
                    await _epodRepository
                        .GetByParcelIdAsync(
                            parcelId);

                if (existingProof != null)
                {
                    TempData["Message"] =
                        "Proof already uploaded.";

                    return RedirectToAction(
                        "DeliveryHistory");
                }

                Epod epod =
                    new Epod
                    {
                        Parcel_Id = parcelId,
                        Proof_File = fileName,
                        Uploaded_By = agentId
                    };

                await _epodRepository.AddAsync(
                    epod);

                await _parcelEventRepository
                    .AddEventAsync(
                        new ParcelEvent
                        {
                            Parcel_Id = parcelId,
                            Status = "delivered",
                            Changed_By_Id = agentId,
                            Note = "Delivery proof uploaded"
                        });
            }

            return RedirectToAction(
                "DeliveryHistory");
        }
    }
}