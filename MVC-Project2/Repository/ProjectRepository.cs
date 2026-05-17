using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.DTO;
using MVC_Project2.Models.JobModels;


namespace MVC_Project2.Repository
{
    public class ProjectRepository:Repository<Project>
    {

        public ProjectRepository(ContextApp context) : base(context)
        {

        }

        public async Task<List<ProjectDto>> GetProjectByUser(int id,string domain)
        {
            return await _dbSet
                .Where(p => p.UserId == id)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Image = domain + p.Image,
                    Description = p.Description,
                    Category = p.Categories
                    .Select(c => new Category
                    {
                        Name = c.Category!.Name,
                        Id = c.CategoryId
                    })
                    .ToList()
                    
                })
                .ToListAsync();
        }
        

    }
}
