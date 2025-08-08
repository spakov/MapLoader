using MapLoader.Fields.Enums;
using MapLoader.JModels.JCommon;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JPlaceFences
{
    /// <summary>
    /// Represents a placed item on the map.
    /// </summary>
    internal class PlaceFence : JModel
    {
        /// <summary>
        /// The type of fence to place.
        /// </summary>
        /// <remarks>Corresponds to <see cref="FenceType"/>.</remarks>
        public object? Type = null;

        /// <summary>
        /// A list of <see cref="Rectangle"/>s to use for placement.
        /// </summary>
        public List<Rectangle>? At = null;
    }
}
