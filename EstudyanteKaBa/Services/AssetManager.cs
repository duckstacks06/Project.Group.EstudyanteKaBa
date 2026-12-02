using EstudyanteKaBa.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    // The ONLY place that loads images from Resources.resx.
    // Forms ask this class for pictures and never touch Resources directly.
    public static class AssetManager
    {
        // Resources.SomeImage creates a NEW Bitmap on every access.
        // We load each image once and reuse it. Never call Dispose() on these.
        private static readonly Dictionary<string, Image> _images = new();

        public static Image? GetImage(string name)
        {
            if (_images.TryGetValue(name, out Image? cached))
                return cached;

            Image? image = Resources.ResourceManager.GetObject(name) as Image;
            if (image == null)
            {
                Debug.WriteLine($"[AssetManager] Missing image resource: {name}");
                return null;
            }

            _images[name] = image;
            return image;
        }

        // Falls back to portrait_default if this person has no picture yet
        public static Image? GetPortrait(string personName)
        {
            return GetImage(AssetNames.PortraitPrefix + personName)
                ?? GetImage(AssetNames.PortraitDefault);
        }
    }
}
