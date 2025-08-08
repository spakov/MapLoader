using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a deluxe barn to place on the farm.
    /// </summary>
    internal class DeluxeBarn : BigBarn
    {
        /// <summary>
        /// A list of pigs to place in the barn.
        /// </summary>
        public List<Animal>? Pigs = null;

        /// <summary>
        /// A list of sheep to place in the barn.
        /// </summary>
        public List<Animal>? Sheep = null;
    }
}
