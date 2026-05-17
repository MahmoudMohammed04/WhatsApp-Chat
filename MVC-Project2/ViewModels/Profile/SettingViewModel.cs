namespace MVC_Project2.ViewModels.Profile
{
    public class SettingViewModel
    {
        public string Avatar { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string JobTitle { get; set; }
        public string Location { get; set; }


        public string? CvFileName { get; set; }
        public string? CvFileSize { get; set; }
        public string? CvUploadDate { get; set; }

    }
}
