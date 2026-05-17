using Microsoft.AspNetCore.Mvc;
using MVC_Project2.Extentions;
using MVC_Project2.Managers.Login_Register;

namespace MVC_Project2.Controllers.LogIn
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AuthManager _authManager;

        public AuthController (AuthManager authManager)
        {
            _authManager = authManager;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromQuery] UserRegister user)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var Result = await _authManager.Register(user.Username, user.Email, user.Password, user.RoleName);

            if(!Result.Success) return Result.ErrorToActionResult();

            return Ok(Result.Data);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var Result = await _authManager.Login(email, password);

            if (!Result.Success) return Result.ErrorToActionResult();
            return Ok(Result.Data);
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout([FromQuery] string token)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _authManager.Logout(token);

         
            return Ok("Logout");
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromQuery]ChangePassword newPasswordData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (newPasswordData.newPassword != newPasswordData.ConfirmPassword)
                return BadRequest("Password Not Match");

            var Result = await _authManager.ChangePassword(newPasswordData.Email,
                                                newPasswordData.OldPassword,
                                                newPasswordData.newPassword);

            if(!Result.Success) return Result.ErrorToActionResult();
            return Ok("Password Changed");
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromQuery] string token)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var Result = await _authManager.Refresh(token);

            if (!Result.Success) return Result.ErrorToActionResult();
            return Ok(Result.Data);
        }


    }

    public class UserRegister
    {
        public string Username { get; set; }
        public string Email { get; set; } 
        public string Password { get; set; }
        public string RoleName { get; set; }
    }

    public class ChangePassword
    {
        public string Email { get; set; }
        public string OldPassword { get; set; }
        public string newPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
