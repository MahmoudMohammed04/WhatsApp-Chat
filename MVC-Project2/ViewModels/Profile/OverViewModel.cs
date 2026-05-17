using MVC_Project2.DTO;
using MVC_Project2.Models.JobModels;

namespace MVC_Project2.ViewModels.Profile
{
    public class OverViewModel
    {
        public string? AboutMe { get; set; }
        public List<Category>? UserCategorys { get; set; }
        public List<ProjectDto>? Projects { get; set; }
    }

    
}
