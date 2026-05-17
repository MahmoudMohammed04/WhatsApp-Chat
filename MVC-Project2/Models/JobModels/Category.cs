using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class Category : Imodel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [JsonIgnore]
        public List<JobCategory>? JobCategories { get; set; }

        public List<ProjectCategory>? ProjectCategories { get; set; }

        public List<UserCategory>? UserCategories { get; set; }
    }
}
