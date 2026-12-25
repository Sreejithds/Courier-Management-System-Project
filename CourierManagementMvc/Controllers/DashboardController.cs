using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult AdminDashboard()
        {
            return View();
        }
    }
}
