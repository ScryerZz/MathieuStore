using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace MathieuStore.Data;

public partial class Service
{
    public Bitmap? ImagePath
    {
        get
        {
            if (string.IsNullOrEmpty(ImageFile) || string.IsNullOrEmpty(Category))
                return null;
            try
            {
                var uri = new Uri($"avares://MathieuStore/Assets/Images/{Category}/{ImageFile}");
                using var stream = AssetLoader.Open(uri);
                return new Bitmap(stream);
            }
            catch
            {
                return null;
            }
        }
    }
}
