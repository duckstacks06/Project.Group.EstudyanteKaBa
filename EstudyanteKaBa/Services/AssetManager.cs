using EstudyanteKaBa.Models;
using EstudyanteKaBa.Properties;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace EstudyanteKaBa.Services
{
    public static class AssetManager
    {
        private static readonly Dictionary<string, Image> _images = new();

        public static Image? GetImage(string name)
        {
            if (_images.TryGetValue(name, out Image? cached))
                return cached;

            Image? image = Resources.ResourceManager.GetObject(name) as Image;

            if (image == null)
                return null;

            _images[name] = image;
            return image;
        }

        public static Image? GetPortrait(Person visitor)
        {
            string classification = visitor is Anomaly ? "A" : "N";
            string variantPrefix =
                $"{AssetNames.PortraitPrefix}{visitor.Name}{classification}";

            string? variantName = GetRandomResourceName(variantPrefix);

            if (variantName != null)
                return GetImage(variantName);

            // Optional compatibility with existing resources such as portrait_Maria.
            return GetImage(AssetNames.PortraitPrefix + visitor.Name)
                ?? GetImage(AssetNames.PortraitDefault);
        }

        public static string GetVoice(Person visitor)
        {
            string classification = visitor is Anomaly ? "A" : "N";
            string specificVoicePrefix =
                $"{AssetNames.VoicePrefix}{visitor.Name}{classification}";

            // Example: voice_MariaN1 or voice_MariaA1
            string? specificVoice = GetRandomResourceName(specificVoicePrefix);

            if (specificVoice != null)
                return specificVoice;

            // Compatibility with an unclassified voice such as voice_Maria.
            string namedVoice = AssetNames.VoicePrefix + visitor.Name;

            if (Resources.ResourceManager.GetObject(namedVoice) != null)
                return namedVoice;

            // Generic randomized fallback:
            // voice_defaultN1, voice_defaultN2, etc.
            string? defaultVariant =
                GetRandomResourceName(AssetNames.VoiceDefaultVariantPrefix);

            return defaultVariant ?? AssetNames.VoiceDefault;
        }

        private static string? GetRandomResourceName(string prefix)
        {
            ResourceSet? resourceSet =
                Resources.ResourceManager.GetResourceSet(
                    CultureInfo.InvariantCulture,
                    true,
                    true);

            if (resourceSet == null)
                return null;

            List<string> matches = resourceSet
                .Cast<DictionaryEntry>()
                .Select(entry => entry.Key?.ToString())
                .Where(name => name != null &&
                    name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Cast<string>()
                .ToList();

            return matches.Count == 0
                ? null
                : matches[Random.Shared.Next(matches.Count)];
        }
    }
}
