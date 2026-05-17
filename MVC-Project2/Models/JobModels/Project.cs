namespace MVC_Project2.Models.JobModels
{
    public class Project:Imodel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string? Image { get; set; }

        public string? Description { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public List<ProjectCategory>? Categories { get; set; } = new List<ProjectCategory>();


       
        
    }
}
