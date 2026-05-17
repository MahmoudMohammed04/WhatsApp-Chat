using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Project2.DTO;
using MVC_Project2.Models.JobModels;
using MVC_Project2.Repository;
using MVC_Project2.ViewModels.Profile;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Profile
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly Repository<Category> _CatRepo;
        private readonly UserManager<User> _UserManager;
        private readonly UserRepository _UserRepository;
        private readonly ProjectRepository _ProjectRepo;
        public ProfileController(
            Repository<Category> CatRepo,
            UserRepository UserRepository,
            UserManager<User> userManager,
            ProjectRepository ProjectRepo)
        {
            _CatRepo = CatRepo;
            _UserManager = userManager;
            _UserRepository = UserRepository;
            _ProjectRepo = ProjectRepo;
        }

        [HttpGet]
        public async Task<IActionResult> ProfileView()
        {

            var result = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (result == null)
                return RedirectToAction("LoginView", "Login");

            OverViewModel model = await _UserRepository.GetAboutWithTags(int.Parse(result));
            

            ViewBag.Categories = await _CatRepo.GetAllAsync();

            return View("Profile", model);
        }

        [HttpGet]
        public async Task<IActionResult> ProtfolioView()
        {
            ProtofolioViewModel model = new ProtofolioViewModel();

            var result = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            model.Projects = await _ProjectRepo.GetProjectByUser(result,$"{Request.Scheme}://{Request.Host}/");

            ViewBag.Categories = await _CatRepo.GetAllAsync();

            return View("Protfolio", model);
        }

        [HttpGet]
        public async Task<IActionResult> SettingView([FromServices] Repository<Location> _LocationRepo)
        {
            SettingViewModel settingViewModel = _UserRepository.DBSet
                .Where(u => u.Id == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                .Select(
                    u => new SettingViewModel
                    {
                        Avatar = $"{Request.Scheme}://{Request.Host}/{u.AvatarImage}" ?? $"{Request.Scheme}://{Request.Host}/avatars/user-png-33842.png",
                        Location = u.Location!.Name ?? "Unknown",
                        UserName = u.UserName,
                        Email = u.Email,
                        JobTitle = u.JobTitle ?? "Unknown"

                    }
                )
                .FirstOrDefault();

            ViewBag.Locations = await _LocationRepo.GetAllAsync();

            return View("Setting",settingViewModel);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Map CategoryIds to actual Category objects inside your repository
            await _UserRepository.UpdateAboutMeAndTags(model, userId);

            return Json(new { success = true });
        }

       


    }
}
