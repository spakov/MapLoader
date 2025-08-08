using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JFarm;

namespace MapLoader.JModels.JFarm.JEntryPoints
{
    /// <summary>
    /// Represents farm entry points.
    /// </summary>
    /// <remarks>Used by <see cref="Farm"/>.</remarks>
    internal class EntryPoints : JModel
    {
        /// <summary>
        /// The entry point from the Backwoods, corresponding to the game's
        /// <c>BackwoodsEntry</c> map property.
        /// </summary>
        public Location? Backwoods = null;

        /// <summary>
        /// The entry point from the Bus Stop, corresponding to the game's
        /// <c>BusStopEntry</c> map property.
        /// </summary>
        public Location? BusStop = null;

        /// <summary>
        /// The entry point from the farm cave, corresponding to the game's
        /// <c>FarmCaveEntry</c> map property.
        /// </summary>
        public Location? FarmCave = null;

        /// <summary>
        /// The entry point from the Cindersap Forest, corresponding to the
        /// game's <c>ForestEntry</c> map property.
        /// </summary>
        public Location? Forest = null;

        /// <summary>
        /// The entry point when using a warp totem, corresponding to the
        /// game's <c>WarpTotemEntry</c> map property.
        /// </summary>
        public Location? WarpTotem = null;
    }
}
