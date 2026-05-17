namespace MVC_Project2.Models.JobModels
{
    public class Education:Imodel
    {
        public int Id { get; set; }
        public string Degree { get; set; }

        public int? UniversityId { get; set; }
        public University University { get; set; }

        public DateTime GraduationDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
