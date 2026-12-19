namespace MapLoader.SMAPI.ContentPacks
{
    /// <summary>
    /// Encapsulates the mod manifest's <c>Assets</c> extra field.
    /// </summary>
    internal class ModAssets
    {
        /// <summary>
        /// The path of the "assets" directory included with the mod.
        /// </summary>
        public string BasePath { get; set; }

        /// <summary>
        /// The path of "down_arrow.png" included with the mod, relative to
        /// the mod's directory.
        /// </summary>
        public string DownArrow { get; set; }

        /// <summary>
        /// The path of "icon.png" included with the mod, relative to the
        /// mod's directory.
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// The path of "world_map.png" included with the mod, relative to the
        /// mod's directory.
        /// </summary>
        public string WorldMap { get; set; }

        /// <summary>
        /// The absolute path of the mod's directory.
        /// </summary>
        /// <remarks>Paths passed to SMAPI must be relative; use this only for
        /// filesystem access.</remarks>
        public string ModPath { get; private set; }

        /// <summary>
        /// Returns the absolute path of <paramref name="relativePath"/>.
        /// </summary>
        /// <param name="relativePath">A path relative to the mod's
        /// directory.</param>
        /// <returns>The absolute path.</returns>
        public string Absolute(string relativePath) => $"{ModPath}/{relativePath}";

        /// <summary>
        /// Initializes a <see cref="ModAssets"/>.
        /// </summary>
        public ModAssets()
        {
            BasePath = string.Empty;
            DownArrow = string.Empty;
            Icon = string.Empty;
            WorldMap = string.Empty;
            ModPath = string.Empty;
        }

        /// <summary>
        /// Normalizes paths in each property with respect to <paramref
        /// name="basePath"/>.
        /// </summary>
        /// <param name="basePath"><inheritdoc cref="ModManager.BasePath"
        /// path="/summary"/></param>
        public void NormalizePaths(string basePath)
        {
            ModPath = basePath;
            DownArrow = $"{BasePath}/{DownArrow}";
            Icon = $"{BasePath}/{Icon}";
            WorldMap = $"{BasePath}/{WorldMap}";
        }
    }
}
