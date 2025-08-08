using MapLoader.JModels;
using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JWarps
{
    /// <summary>
    /// Represents a warp, corresponding to an entry in the game's <c>Warp</c>
    /// map property.
    /// </summary>
    internal class WarpPair : JModel
    {
        /// <summary>
        /// The location on the map from which to warp.
        /// </summary>
        public Location? From = null;

        /// <summary>
        /// The location on the map to which to warp.
        /// </summary>
        public Location? To = null;
    }
}
