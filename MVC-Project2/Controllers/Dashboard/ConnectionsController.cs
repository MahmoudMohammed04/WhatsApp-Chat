using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
    public class ConnectionsController : Controller
    {
        private readonly UsersManager _usersManager;
        private readonly ConnectionManager _connectionManager;
        private readonly UserManager<User> _userManager;

        public ConnectionsController(UsersManager usersManager,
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

        [HttpGet("Get")]
        public async Task<ActionResult<List<UserDTO>>> GetConnections([FromQuery] int page = 1)
        {

            return Ok(await _connectionManager.GetConnections(GetUserId(), $"{Request.Scheme}://{Request.Host.Value}", page));
        }

        [HttpPost("Add")]
        public async Task<ActionResult> AddConnection([FromQuery] int ReceiverId)
        {
            int UserId = GetUserId();

            var user = await _userManager.FindByIdAsync(ReceiverId.ToString());

            if (!ModelState.IsValid || UserId == ReceiverId)
                return BadRequest();

            if (user == null)
                return NotFound();

            var connection = await _connectionManager.AddConnection(UserId, ReceiverId);

            return (connection.Item1 == null && connection.Item2 == null) ? BadRequest("Could not connect") : Ok(connection);


        }

        [HttpDelete("Remove")]
        public async Task<ActionResult> RemoveConnection([FromQuery] int ReceiverId)
        {
            int UserId = GetUserId();

            var user = await _userManager.FindByIdAsync(ReceiverId.ToString());

            if (!ModelState.IsValid || UserId == ReceiverId)
                return BadRequest();

            if (user == null)
                return NotFound();

            await _connectionManager.DeleteConnection(UserId, ReceiverId);

            return Ok("Deleted");

        }

        [HttpPut("Update")]
        public async Task<IActionResult> HandleConnection(int receiverId, ConnectStateEnum state)
        {
            int userId = GetUserId();

            if (!ModelState.IsValid || userId == receiverId)
                return BadRequest();

            var result = await _connectionManager.UpdateConnection(userId, receiverId, state);

            if (!result.Success)
                return result.ErrorToActionResult();

            return Ok(result.Data);
        }
    }
}
