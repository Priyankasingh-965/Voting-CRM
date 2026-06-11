using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace votersurvey.Models
{
    public class FileUploader
    {
        private const int MaxFileSizeBytes = 50 * 1024 * 1024;

        // Existing Method (MVC ke liye)
        public static string UploadImage(HttpPostedFileBase File, string folderName)
        {
            var allowedExtensions = new[]
            {
            ".jpeg", ".jpg", ".png", ".gif",
            ".pdf", ".docx", ".svg", ".jfif"
        };

            return UploadFile(File, folderName, allowedExtensions);
        }

        // New Method (Web API ke liye)
        public static string UploadImage(HttpPostedFile File, string folderName)
        {
            var allowedExtensions = new[]
            {
            ".jpeg", ".jpg", ".png", ".gif",
            ".pdf", ".docx", ".svg", ".jfif"
        };

            return UploadFile(File, folderName, allowedExtensions);
        }

        // Existing Private Method
        private static string UploadFile(HttpPostedFileBase File, string folderName, string[] allowedExtensions)
        {
            if (File == null || File.ContentLength == 0)
                return null;

            if (File.ContentLength > MaxFileSizeBytes)
                return "file_too_large";

            string ext = Path.GetExtension(File.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                return "not_allowed";

            string uniqueFileName = Guid.NewGuid() + ext;

            string folderPath = HttpContext.Current.Server.MapPath("~/" + folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string physicalPath = Path.Combine(folderPath, uniqueFileName);

            File.SaveAs(physicalPath);

            return "/" + folderName + "/" + uniqueFileName;
        }

        // New Private Method for HttpPostedFile
        private static string UploadFile(HttpPostedFile File, string folderName, string[] allowedExtensions)
        {
            if (File == null || File.ContentLength == 0)
                return null;

            if (File.ContentLength > MaxFileSizeBytes)
                return "file_too_large";

            string ext = Path.GetExtension(File.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                return "not_allowed";

            string uniqueFileName = Guid.NewGuid() + ext;

            string folderPath = HttpContext.Current.Server.MapPath("~/" + folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string physicalPath = Path.Combine(folderPath, uniqueFileName);

            File.SaveAs(physicalPath);

            return "/" + folderName + "/" + uniqueFileName;
        }
    }
}