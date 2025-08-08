using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a big barn to place on the farm.
    /// </summary>
    internal class BigBarn : Barn
    {
        /// <summary>
        /// A list of goats to place in the barn.
        /// </summary>
        public List<Animal>? Goats = null;
    }
}
