using BunnyCDN.Net.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Project2.DTO;
using MVC_Project2.Managers.Files;
using MVC_Project2.Models.JobModels;
using MVC_Project2.Repository;
using MVC_Project2.Services.Bunny;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Profile
{
    [Authorize]
    public class ProjectController : Controller
    {
        private readonly ProjectRepository _ProjectRepo;
        private readonly FileManager _fileStorageService;
        
        public ProjectController(
            ProjectRepository ProjectRepo,
            FileManager fileStorageService)
        {
            _ProjectRepo = ProjectRepo;
            _fileStorageService = fileStorageService;
        }

 


        [HttpPost]
        public async Task<IActionResult> DeleteProject(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Project projectImage = await _ProjectRepo.WhereAsync(p => p.Id == id);
            bool isDeleted = await _fileStorageService.DeleteFileAsync(projectImage.Image);

            

            await _ProjectRepo.DeleteAsync(id);
            await _ProjectRepo.SaveChangesAsync();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> AddProject([FromForm] AddProjectDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!model.Image.ContentType.StartsWith("image/"))
                return BadRequest("Only images allowed");

            if (model.Image.Length > 5_000_000)
                return BadRequest("Max 5MB");

            string imageUrl = await _fileStorageService.SaveFileAsync(model.Image, "projects");

            Project project = new Project
            {
                Name = model.Name,
                Description = model.Description,
                Image = imageUrl,
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                Categories = model.CategoryIds
                .Select(c => new ProjectCategory
                {
                    CategoryId = c
                }).ToList()
            };

            await _ProjectRepo.AddAsync(project);
            await _ProjectRepo.SaveChangesAsync();


            return Ok(project.Id);

        }
    }
}
