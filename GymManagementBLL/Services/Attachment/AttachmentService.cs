


using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Attachment
{
    public class AttachmentService : IAttachementService
    {


        private readonly IWebHostEnvironment WebHost;
        private readonly long maxFileSize= 5* 1024 * 1024; // 5 MB
        private readonly string[] allowExtensions= { ".jpg", ".jpeg", ".png" };
        public AttachmentService(IWebHostEnvironment webHost)
        {
            WebHost = webHost;
        }



        public bool delete(string fileName, string folderName)
        {
            try {
                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                {
                    return false;
                }
                var fullPath = Path.Combine(WebHost.WebRootPath, "imges", folderName, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }

                return false;
            }
            catch 
            {
                return false;
            }
        }

        public string? Upload(IFormFile file, string folderName)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return null;

                if (file.Length > maxFileSize)
                    return null;

                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowExtensions.Contains(extension))
                    return null;

                var uploadsFolder = Path.Combine(WebHost.WebRootPath, "images", folderName);
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var FileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(uploadsFolder, FileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                return FileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to upload file: {ex}");
                return null;
            }
        }
    }
}
