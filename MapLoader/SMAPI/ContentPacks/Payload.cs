using StardewModdingAPI;
using System.IO;

namespace MapLoader.SMAPI.ContentPacks
{
    /// <summary>
    /// Encapsulates the content pack's payload.
    /// </summary>
    internal class Payload
    {
        /// <summary>
        /// The absolute path of the "assets" directory in the content pack.
        /// </summary>
        public string? AbsoluteAssetsBasePath { get; set; }

        /// <summary>
        /// The relative path of the "assets" directory in the content pack.
        /// </summary>
        public string? AssetsBasePath { get; set; }

        /// <summary>
        /// The absolute path of the "config" directory in the content pack.
        /// </summary>
        public string? ConfigBasePath { get; set; }

        /// <summary>
        /// The path of the "assets" directory relative to the content pack.
        /// </summary>
        public string? ContentPackRelativeAssetsBasePath { get; set; }

        /// <summary>
        /// The absolute path of "Map.json" in the content pack.
        /// </summary>
        public string? Map { get; set; }

        /// <summary>
        /// The absolute path of "Farm.json" in the content pack.
        /// </summary>
        public string? Farm { get; set; }

        /// <summary>
        /// The absolute path of "Farmhouse.json" in the content pack.
        /// </summary>
        public string? Farmhouse { get; set; }

        /// <summary>
        /// Initializes a <see cref="Payload"/>.
        /// </summary>
        /// <remarks>Verifies existence of files and directories and sets
        /// properties to <c>null</c> if they do not exist.</remarks>
        /// <param name="absoluteBasePath"><inheritdoc
        /// cref="IContentPack.DirectoryPath" path="/summary"/></param>
        /// <param name="relativePathPrefix">The content pack's base path relative
        /// to <paramref name="absoluteBasePath"/>.</param>
        public Payload(string absoluteBasePath, string relativePathPrefix)
        {
            ContentPackRelativeAssetsBasePath = "assets";
            AssetsBasePath = $"{relativePathPrefix}/{ContentPackRelativeAssetsBasePath}";

            if (!Directory.Exists($"{absoluteBasePath}/{AssetsBasePath}"))
            {
                ContentPackRelativeAssetsBasePath = null;
                AssetsBasePath = null;
                AbsoluteAssetsBasePath = null;
            }
            else
            {
                AbsoluteAssetsBasePath = Path.GetFullPath($"{absoluteBasePath}/{AssetsBasePath}");
            }

            ConfigBasePath = Path.GetFullPath($"{absoluteBasePath}/{relativePathPrefix}/config");

            if (!Directory.Exists(ConfigBasePath))
            {
                ConfigBasePath = null;
            }

            Map = $"{ConfigBasePath}/Map.json";

            if (!File.Exists(Map))
            {
                Map = null;
            }

            Farm = $"{ConfigBasePath}/Farm.json";

            if (!File.Exists(Farm))
            {
                Farm = null;
            }

            Farmhouse = $"{ConfigBasePath}/Farmhouse.json";

            if (!File.Exists(Farmhouse))
            {
                Farmhouse = null;
            }
        }
    }
}
