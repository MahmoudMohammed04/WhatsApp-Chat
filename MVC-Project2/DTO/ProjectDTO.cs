using MVC_Project2.Models.JobModels;

namespace MVC_Project2.DTO
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Image { get; set; }
        public string Description { get; set; }
        public List<Category>? Category { get; set; }

    }

    public class AddProjectDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<int> CategoryIds { get; set; } = new List<int>();

        public IFormFile? Image { get; set; }

    }
}
