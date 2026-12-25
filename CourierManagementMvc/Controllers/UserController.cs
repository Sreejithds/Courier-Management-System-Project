using CourierManagementMvc.Models;
using CourierManagementMvc.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CourierManagementMvc.Controllers
{
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;

        public UserController(
            UserRepository userRepository)
        {
            _userRepository =
                userRepository;
        }

        // CREATE PAGE
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        // SAVE USER
        [HttpPost]
        public async Task<IActionResult> CreateUser(
            User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            await _userRepository.AddAsync(
                user);

            TempData["Message"] =
                "User created successfully.";

            return RedirectToAction(
                "CreateUser");
        }

        // MANAGERS LIST
        public async Task<IActionResult> DisplayManagers()
        {
            var managers =
                await _userRepository
                    .GetManagersAsync();

            return View(managers);
        }

        // AGENTS LIST
        public async Task<IActionResult> DisplayAgents()
        {
            var agents =
                await _userRepository
                    .GetAgentsAsync();

            return View(agents);
        }

        // UPDATE USER
        [HttpPost]
        public async Task<IActionResult> EditUser(
            User user)
        {
            await _userRepository
                .UpdateAsync(user);

            if (user.Role == "BranchManager")
            {
                return RedirectToAction(
                    "DisplayManagers");
            }

            return RedirectToAction(
                "DisplayAgents");
        }

        // DELETE USER
        public async Task<IActionResult> DeleteUser(
            long id,
            string role)
        {
            await _userRepository
                .DeleteAsync(id);

            if (role == "BranchManager")
            {
                return RedirectToAction(
                    "DisplayManagers");
            }

            return RedirectToAction(
                "DisplayAgents");
        }
    }
}