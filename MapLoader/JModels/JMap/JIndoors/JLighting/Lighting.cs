namespace MapLoader.JModels.JMap.JIndoors.JLighting
{
    /// <summary>
    /// Represents indoors lighting configuration.
    /// </summary>
    internal class Lighting : JModel
    {
        /// <summary>
        /// Whether to ignore lighting tiles on the <c>Front</c> and
        /// <c>Buildings</c> map layers.
        /// </summary>
        public object? IgnoreLightingTiles = null;

        /// <summary>
        /// Ambient lighting settings for the map.
        /// </summary>
        public AmbientLighting? AmbientLighting = null;

        /// <summary>
        /// Window lighting configuration.
        /// </summary>
        public WindowLights? WindowLights = null;
    }
}
