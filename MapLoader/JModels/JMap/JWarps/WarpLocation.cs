using MapLoader.JModels;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JWarps
{
    /// <summary>
    /// Represents warps on the map, corresponding to the set of warps in the
    /// game's <c>Warp</c> map property that are associated with a single
    /// game location.
    /// </summary>
    internal class WarpLocation : JModel
    {
        /// <summary>
        /// The name of the game location to which to warp.
        /// </summary>
        public object? To = null;

        /// <summary>
        /// List of warps associated with this game location.
        /// </summary>
        public List<WarpPair>? WarpPairs = null;
    }
}
