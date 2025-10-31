using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Attachment
{
    public interface IAttachementService
    {
        string? Upload(IFormFile file, string folderName);
        bool delete(string fileName,string folderName);
    }
}
