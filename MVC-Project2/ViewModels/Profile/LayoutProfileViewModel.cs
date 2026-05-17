namespace MVC_Project2.ViewModels.Profile
{
    public class LayoutProfileViewModel
    {
        public string? Avatar { get; set; }
        public string? UserName { get; set; }
        public string? location { get; set; }

        public string? JobTitle { get; set; }

        public string? CVFile { get; set; }

        public int connections { get; set; }
        public int jobOffers { get; set; }
    }
}
