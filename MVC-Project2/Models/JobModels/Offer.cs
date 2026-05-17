using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Project2.Models.JobModels
{
    public class Offer:Imodel
    {
      
        public int ApplicantId { get; set; }
        public User User { get; set; }

        public int EmployerId { get; set; }
        public User Employer { get; set; }

     
        public int JobId { get; set; }
        public Job Job { get; set; }
    }
}
