using MVC02.Services.Interfaces;

namespace MVC02.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtentions = {".jpg", ".jpeg", ".png"};
        private readonly IWebHostEnvironment env;

        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            //1) Check Stream
            if (fileStream is null || fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;

            //2) Check File Size
            if (fileStream.Length > MaxFileSize) return null;

            //3) Check File Extention [.jpg , .jpeg , .png]
            var Extention = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extention) || !AllowedExtentions.Contains(Extention)) return null;

            //4) Locate Folder
            var uploadFolderPath = GetFolderPath(folderName);
            //Ask App to create folder auto
            Directory.CreateDirectory(uploadFolderPath);

            //5) Make file name uniqe
            var storedFileName = $"{Guid.NewGuid()}{Extention}";

            //6) Build full path
            var fileFullPath = Path.Combine(uploadFolderPath, storedFileName);

            try
            {
                //7) Copy to file stream 
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }

        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.ContentRootPath, folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                //D:\Route\BackEnd\MVC02\MVC02.csproj\MembersPhoto\fjoomsdowdjnd.png
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return (stream, contentType);

        }
    }
}
