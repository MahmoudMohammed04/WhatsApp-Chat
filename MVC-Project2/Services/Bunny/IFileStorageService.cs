namespace MVC_Project2.Services.Bunny
{
    public interface IFileStorageService
    {
        Task<string> UploadAsync(IFormFile file, string folder);
        Task<bool> DeleteAsync(string filePath, string folder);
    }

}
