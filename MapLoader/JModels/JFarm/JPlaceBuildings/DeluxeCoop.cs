using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a deluxe coop to place on the farm.
    /// </summary>
    internal class DeluxeCoop : BigCoop
    {
        /// <summary>
        /// A list of rabbits to place in the coop.
        /// </summary>
        public List<Animal>? Rabbits = null;
    }
}
