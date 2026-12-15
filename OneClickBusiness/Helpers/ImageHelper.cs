using System;
using System.Drawing;
using System.IO;

namespace OneClickBusiness.Helpers
{
    public static class ImageHelper
    {
        public static string SaveImage(Image image, string imageLocation)
        {
            if (image == null)
                return "";

            string imagesFolder =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Images");

            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            string extension =
                Path.GetExtension(imageLocation);

            string imageName =
                Guid.NewGuid() + extension;

            string fullPath =
                Path.Combine(imagesFolder, imageName);

            image.Save(fullPath);

            return imageName;
        }
    }
}