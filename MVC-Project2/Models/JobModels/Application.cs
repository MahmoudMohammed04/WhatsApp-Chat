using Microsoft.EntityFrameworkCore;
using MVC_Project2.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class Application:Imodel
    {
        public int Id { get; set; }

        [ForeignKey(nameof(Applicant))]
        public int ApplicantId { get; set; }

        [JsonIgnore]
        public User Applicant { get; set; }
        public int JobId { get; set; }
        [JsonIgnore]
        public Job Job { get; set; }
       
        public ApplicationStatusEnum Status { get; set; }
    }
}
