using System.ComponentModel.DataAnnotations;

namespace MVC_Project2.Models.JobModels
{
    public class UserCategory:Imodel
    {

        public int userId { get; set; }
        public User User { get; set; }
   
        public int categoryId { get; set; }
        public Category Category { get; set; }
    }
}
