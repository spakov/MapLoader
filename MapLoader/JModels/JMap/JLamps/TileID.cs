using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JLamps
{
    /// <summary>
    /// Represents a day-night pair of tile IDs.
    /// </summary>
    internal class TileID : JModel
    {
        /// <summary>
        /// The daytime tile ID.
        /// </summary>
        public object? Day = null;

        /// <summary>
        /// The nighttime tile ID.
        /// </summary>
        public object? Night = null;
    }
}
