using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JGroundItems
{
    /// <summary>
    /// Represents ground items on the map.
    /// </summary>
    internal class GroundItem : JModel
    {
        /// <summary>
        /// The maximum number of items that can be on the ground.
        /// </summary>
        public object? MaximumOnGround = null;

        /// <summary>
        /// The location of the ground items.
        /// </summary>
        public Rectangle? Area = null;

        /// <summary>
        /// Sets of ground items.
        /// </summary>
        public List<ItemSet>? ItemSets = null;
    }
}
