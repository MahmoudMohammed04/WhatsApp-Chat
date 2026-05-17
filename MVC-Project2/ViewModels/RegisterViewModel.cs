using MVC_Project2.Models.JobModels;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project2.DTOS
{
    public class RegisterViewModel
    {

        [Required]
        public string Username { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string RoleName { get; set; }

        public List<Role> Roles { get; set; } = new();
    }
}
