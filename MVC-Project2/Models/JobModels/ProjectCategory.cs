using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project2.Models.JobModels
{
    public class ProjectCategory:Imodel
    {
    
        public int ProjectId { get; set; }
        public Project Project { get; set; }
     
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        
    }
}
