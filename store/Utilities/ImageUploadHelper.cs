using System;
using System.IO;
using System.Web;

namespace store.Utilities
{
    public static class ImageUploadHelper
    {
        public static string SaveUploadedImage(HttpPostedFileBase file, string folderVirtualPath, HttpServerUtilityBase server)
        {
            if (file == null || !file.IsImage())
                return null;

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var physicalPath = server.MapPath(folderVirtualPath + fileName);
            file.SaveAs(physicalPath);
            return fileName;
        }

        public static void DeleteImageIfExists(string fileName, string folderVirtualPath, HttpServerUtilityBase server)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            var physicalPath = server.MapPath(folderVirtualPath + fileName);
            if (File.Exists(physicalPath))
                File.Delete(physicalPath);
        }

        public static string SaveCkeEditorImage(HttpPostedFileBase upload, string folderVirtualPath, HttpServerUtilityBase server, out string message)
        {
            message = string.Empty;
            if (upload == null || upload.ContentLength <= 0)
                return null;

            try
            {
                var fileName = DateTime.Now.ToString("yyyyMMdd-HHMMssff") + Path.GetExtension(upload.FileName).ToLower();
                var folderPath = server.MapPath(folderVirtualPath);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                upload.SaveAs(Path.Combine(folderPath, fileName));
                message = "تصویر با موفقیت ذخیره شد";
                return fileName;
            }
            catch
            {
                message = "There was an issue uploading";
                return null;
            }
        }
    }
}
