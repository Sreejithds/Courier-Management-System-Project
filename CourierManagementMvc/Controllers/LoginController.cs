using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserRepository _userRepository;

        public LoginController(
            UserRepository userRepository)
        {
            _userRepository =
                userRepository;
        }

        // LOGIN PAGE
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // LOGIN
       
        [HttpPost]
        public async Task<IActionResult> Index(
    LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user =
    await _userRepository.LoginAsync(
        model.Email,
        model.Password);

            if (user == null)
            {
                ViewBag.Error =
                    "Invalid Email or Password";

                return View(model);
            }

            // SESSION

            HttpContext.Session.SetString(
                "UserId",
                user.Id.ToString());

            HttpContext.Session.SetString(
                "UserName",
                user.Name);

            HttpContext.Session.SetString(
                "Role",
                user.Role);

            if (user.Branch_Id != null)
            {
                HttpContext.Session.SetString(
                    "BranchId",
                    user.Branch_Id.ToString());
            }

            // ROLE BASED REDIRECTION

            if (user.Role == "Admin")
            {
                return RedirectToAction(
                    "AdminDashboard",
                    "Dashboard");
            }

            if (user.Role == "BranchManager")
            {
                return RedirectToAction(
                    "BranchManagerDashboard",
                    "BranchManager");
            }

            if (user.Role == "DeliveryAgent")
            {
                return RedirectToAction(
                    "DeliveryAgentDashboard",
                    "DeliveryAgent");
            }

            return RedirectToAction(
                "Index");
        }

        // LOGOUT

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Index");
        }
    }
}