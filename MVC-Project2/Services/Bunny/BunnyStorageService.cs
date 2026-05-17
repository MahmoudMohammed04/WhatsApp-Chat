using BunnyCDN.Net.Storage;

namespace MVC_Project2.Services.Bunny
{
    public class BunnyStorageService : IFileStorageService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public BunnyStorageService(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public async Task<string> UploadAsync(IFormFile file, string folder)
        {
            var storageZone = _config["Bunny:StorageZone"];
            var apiKey = _config["Bunny:ApiKey"];
            var region = _config["Bunny:Region"];
            var pullZone = _config["Bunny:PullZone"];

            var bunny = new BunnyCDNStorage(storageZone,apiKey);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = $"/{storageZone}/{folder}/{fileName}";

         
            using var stream = file.OpenReadStream();
            await bunny.UploadAsync(stream, filePath, true);

            return $"{pullZone}/{folder}/{fileName}";
        }


        public async Task<bool> DeleteAsync(string filePath, string folder)
        {
            var storageZone = _config["Bunny:StorageZone"];
            var apiKey = _config["Bunny:ApiKey"];
            var region = _config["Bunny:Region"];

            var bunny = new BunnyCDNStorage(storageZone, apiKey);

            int index = filePath.LastIndexOf('/');
            

            filePath = filePath.Substring(index + 1);

            var deleteUrl = $"/{storageZone}/{folder}/{filePath}";

            return await bunny.DeleteObjectAsync(deleteUrl);

        }
    }

}
