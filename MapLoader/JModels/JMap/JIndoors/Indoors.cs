using MapLoader.JModels.JMap.JIndoors.JLighting;

namespace MapLoader.JModels.JMap.JIndoors
{
    /// <summary>
    /// Represents an indoors location.
    /// </summary>
    internal class Indoors : JModel
    {
        /// <summary>
        /// Whether to treat the map as a greenhouse.
        /// </summary>
        public object? IsGreenhouse = null;

        /// <summary>
        /// Whether to treat the map as if it's outdoors.
        /// </summary>
        public object? TreatAsOutdoors = null;

        /// <summary>
        /// Whether to enable indoors water logic.
        /// </summary>
        public object? WaterLogic = null;

        /// <summary>
        /// Lighting settings for the map.
        /// </summary>
        public Lighting? Lighting = null;
    }
}
