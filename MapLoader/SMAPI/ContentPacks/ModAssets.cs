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
        /// The path of "down_arrow.png" included with the mod.
        /// </summary>
        public string DownArrow { get; set; }

        /// <summary>
        /// The path of "icon.png" included with the mod.
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// The path of "world_map.png" included with the mod.
        /// </summary>
        public string WorldMap { get; set; }

        /// <summary>
        /// Initializes a <see cref="ModAssets"/>.
        /// </summary>
        public ModAssets()
        {
            BasePath = string.Empty;
            DownArrow = string.Empty;
            Icon = string.Empty;
            WorldMap = string.Empty;
        }

        /// <summary>
        /// Normalizes paths in each property with respect to <paramref
        /// name="basePath"/>.
        /// </summary>
        /// <param name="basePath"><inheritdoc cref="ModManager.BasePath"
        /// path="/summary"/></param>
        public void NormalizePaths(string basePath)
        {
            BasePath = $"{basePath}/{BasePath}";
            DownArrow = $"{BasePath}/{DownArrow}";
            Icon = $"{BasePath}/{Icon}";
            WorldMap = $"{BasePath}/{WorldMap}";
        }
    }
}
