using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class JobCategory:Imodel
    {
        
        public int JobId { get; set; }
        [JsonIgnore]
        public Job Job { get; set; }

        public int CategoryId { get; set; }

        [JsonIgnore]
        public Category Category { get; set; }

    }
}
