using MapLoader.JModels.JCommon;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JGroundItems
{
    /// <summary>
    /// Represents a set of ground items.
    /// </summary>
    internal class ItemSet : JModel
    {
        /// <summary>
        /// The maximum number of ground items in this set that should spawn
        /// per day.
        /// </summary>
        public object? MaximumPerDay = null;

        /// <summary>
        /// The seasons during which ground items should spawn.
        /// </summary>
        public Seasons? During = null;

        /// <summary>
        /// Ground items.
        /// </summary>
        public List<Item>? Items = null;
    }
}
