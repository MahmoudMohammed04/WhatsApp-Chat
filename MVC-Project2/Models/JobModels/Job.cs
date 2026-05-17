using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class Job:Imodel,IValidatableObject
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }

        [ForeignKey(nameof(Location))]
        public int LocationId { get; set; }
        [JsonIgnore]
        public Location Location { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        [Range(0, 999999)]
        public decimal MaxSalary { get; set; }
        [Range(0, 999999)]
        public decimal MinSalary { get; set; }

        [ForeignKey(nameof(User))]
        public int EmployerId { get; set; }

        [JsonIgnore]
        public User Employer { get; set; }

        [JsonIgnore]
        public List<JobCategory> JobCategories { get; set; } = new();

        public List<Application>? Applications { get; set; }

        public List<Offer>? Offers { get; set; }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MinSalary > MaxSalary)
            {
                yield return new ValidationResult(
                    "MinSalary cannot be greater than MaxSalary",
                    new[] { nameof(MinSalary), nameof(MaxSalary) });
            }
        }
    }
}
