using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC_Project2.Extentions;
using MVC_Project2.Managers.Users;
using MVC_Project2.Models.Enums;
using MVC_Project2.Models.JobModels;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Dashboard
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly UsersManager _usersManager;
        private readonly ConnectionManager _connectionManager;
        private readonly UserManager<User> _userManager;

        public UserController(UsersManager usersManager,
            ConnectionManager connectionManager,
            UserManager<User> userManager)
        {
            _usersManager = usersManager;
            _connectionManager = connectionManager;
            _userManager = userManager;
        }

        private int GetUserId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException();

            return int.Parse(id);
        }


        [HttpGet("Search")]
        public async Task<ActionResult<List<UserDTO>>> Search(
            [FromQuery]UserReciver filter)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var users = await _usersManager.SearchUsers(GetUserId(),
                filter.page,
                filter.Name,
                filter.Role,
                filter.CategoryIds,
                filter.LocationId,
                $"{Request.Scheme}://{Request.Host.Value}");

            return Ok(users);
        }

       
    }
}
