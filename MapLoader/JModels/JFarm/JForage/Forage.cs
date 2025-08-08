using MapLoader.JModels;

namespace MapLoader.JModels.JFarm.JForage
{
    /// <summary>
    /// Represents forage properties on the map.
    /// </summary>
    internal class Forage : JModel
    {
        /// <summary>
        /// Whether to enable beach farm forage areas.
        /// </summary>
        public object? BeachForage = null;

        /// <summary>
        /// Whether to enable forest farm forage areas.
        /// </summary>
        public object? ForestForage = null;
    }
}
