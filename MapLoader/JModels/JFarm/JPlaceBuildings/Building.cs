using MapLoader.JModels;
using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a building to place on the farm.
    /// </summary>
    internal abstract class Building : JModel
    {
        /// <summary>
        /// The location of the building.
        /// </summary>
        public Location? At = null;
    }
}
