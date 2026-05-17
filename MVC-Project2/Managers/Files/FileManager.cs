namespace MVC_Project2.Managers.Files
{
    public class FileManager
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        public FileManager(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> SaveFileAsync(IFormFile file,string FolderName)
        {
            if(file == null || file.Length == 0)
                throw new ArgumentNullException("file is null or empty");

            if(file.Length > 10 * 1024 * 1024)
                throw new ArgumentException("File size must be less than 10MB");

            string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", FolderName);

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            var filePath = Path.Combine(uploadFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("uploads", FolderName, uniqueFileName)
                    .Replace("\\", "/");
        }


        public Task<bool> DeleteFileAsync(string filePath)
        {
            if(string.IsNullOrEmpty(filePath))
                return Task.FromResult(true);

            string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }



    }
}
