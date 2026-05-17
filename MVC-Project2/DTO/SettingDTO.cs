using MVC_Project2.Models.JobModels;

namespace MVC_Project2.DTO
{
    public class SettingDTO
    {
        public IFormFile? Avatar { get; set; }
        public IFormFile? CV { get; set; }

        public int? Location { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? JobTitle { get; set; }

        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
