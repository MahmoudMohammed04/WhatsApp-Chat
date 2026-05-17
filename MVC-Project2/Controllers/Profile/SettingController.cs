using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Project2.DTO;
using MVC_Project2.Managers.Files;
using MVC_Project2.Models.JobModels;
using MVC_Project2.Repository;
using MVC_Project2.Services.Bunny;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Profile
{
    public class SettingController : Controller
    {
        private readonly FileManager _fileStorageService;
        private readonly UserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public SettingController(
            FileManager fileStorageService,
            UserRepository userRepository,
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _fileStorageService = fileStorageService;
            _userRepository = userRepository;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromForm] SettingDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userRepository.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            if (user == null)
                return Unauthorized();
         

            if(model.Email != user.Email)
            {
                var emailExists = await _userManager.FindByEmailAsync(model.Email);
                if (emailExists != null)
                    return BadRequest("Email already exists");
                user.Email = model.Email;
            }

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var result = await _userManager.ChangePasswordAsync(
                    user,
                    model.CurrentPassword,
                    model.NewPassword);

                if (!result.Succeeded)
                    return BadRequest(result.Errors);
            }


            user.UserName = model.UserName;
            user.JobTitle = model.JobTitle;
            user.LocationId = model.Location;


            if (model.Avatar != null)
            {
                if (user.AvatarImage != null)
                    await _fileStorageService.DeleteFileAsync(user.AvatarImage);

                user.AvatarImage = await _fileStorageService.SaveFileAsync(model.Avatar, "avatars");
            }

            if (model.CV != null)
            {
                if (user.CvFile != null)
                    await _fileStorageService.DeleteFileAsync(user.CvFile);

                user.CvFile = await _fileStorageService.SaveFileAsync(model.CV, "cvs");
            }


            await _userManager.UpdateAsync(user);

            return Ok("Success Saved");
        }


        [HttpPost]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _userRepository.DeleteAsync(userId);
            await _signInManager.SignOutAsync();
            return Ok("Success Logout");
        }
    }
}
