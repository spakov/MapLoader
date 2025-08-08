using MapLoader.JModels.JCommon;
using MapLoader.JModels.JMap.JOutdoors;

namespace MapLoader.JModels.JMap.JOutdoors.JQuarry
{
    /// <summary>
    /// Represents quarry location properties for an outdoor map.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class Quarry : JModel
    {
        /// <summary>
        /// The location of the quarry, corresponding to the game's
        /// <c>SpawnMountainFarmOreRect</c> map property.
        /// </summary>
        public Rectangle? Area = null;
    }
}
