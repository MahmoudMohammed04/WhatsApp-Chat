using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Project2.Extentions;
using MVC_Project2.Managers.Jobs;
using MVC_Project2.Models.JobModels;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Dashboard
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : Controller
    {
        private readonly JobManager _jobManager;
        public JobController(JobManager jobManager)
        {
            _jobManager = jobManager;
        }

        private int GetUserId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException();

            return int.Parse(id);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateJob([FromQuery] JobReciver job)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);

            var UserId = GetUserId();
            var result = await _jobManager.CreateJob(UserId, job);

            if (!result.Success) return result.ErrorToActionResult();

            return Ok(result.Data.Id);
        }

        [HttpGet("Search")]
        public async Task<ActionResult<List<JobDTO>>> SearchJob([FromQuery] int page,[FromQuery]JobFilter filter)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var jobs = await _jobManager.Search(filter,page);
            return jobs == null ? BadRequest("Could not get") : Ok(jobs);
        }

        [HttpGet("Get")]
        public async Task<ActionResult<JobDTO>> GetJob([FromQuery] int jobId)
        {
            var job = await _jobManager.GetJob(jobId);
            return job == null ? BadRequest("Could not get") : Ok(job);
        }

        [HttpDelete("Delete")]
        public async Task<ActionResult<int>> DeleteJob([FromQuery] int jobId)
        {
            var UserId = GetUserId();
            await _jobManager.DeleteJob(jobId);
            return  Ok("Deleted");
        }

        [HttpPost("Apply")]
        public async Task<ActionResult<int>> ApplyJob([FromQuery] int jobId)
        {
            var UserId = GetUserId();
            var application = await _jobManager.ApplyJob(UserId, jobId);
            return application == null ? BadRequest("Could not apply") : Ok(application.Id);
        }
    }
}
