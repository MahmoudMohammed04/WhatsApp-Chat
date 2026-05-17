using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Project2.Context;
using MVC_Project2.DTOS;
using MVC_Project2.Models.JobModels;
using MVC_Project2.Repository;
using MVC_Project2.ViewModels;
using System.Threading.Tasks;

namespace MVC_Project2.Controllers.LogIn
{ 
    public class LoginController : Controller
    {
        private readonly Repository<Role> _ReleRepo;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public LoginController(
            Repository<Role> repository,
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {

            _ReleRepo = repository;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult LoginView()
        {
            return View("LoginView", new LoginViewModel());
        }

        public async Task<IActionResult> RegisterView()
        {
            var user = new RegisterViewModel();
            user.Roles = await _ReleRepo.GetAllAsync();
            return View("RegisterView",user);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel user)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var userEntity = new User
            {
                UserName = user.Username,
                Email = user.Email,
            };

            var result = await _userManager.CreateAsync(userEntity,user.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                user.Roles = await _ReleRepo.GetAllAsync();
                return View("RegisterView", user);
            }

            await _userManager.AddToRoleAsync(userEntity, user.RoleName);




            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel user)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Invalid Login Attempt");
                return View("LoginView", user);
            }

            var userEntity = await _userManager.FindByEmailAsync(user.Email);

            if (userEntity == null)
            {
                ModelState.AddModelError("", "Email Not Exist");
                return View("LoginView", user);
            }
            var result = await _signInManager.PasswordSignInAsync(userEntity.UserName, user.Password, user.RememberMe, false);

            if(!result.Succeeded)
            {
                ModelState.AddModelError("", "Email or Password Not Correct");
                return View("LoginView", user);
            }

            return RedirectToAction("ProfileView", "Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("LoginView", "Login");
        }

    }
}
