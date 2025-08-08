using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a coop to place on the farm.
    /// </summary>
    internal class Coop : AnimalBuilding
    {
        /// <summary>
        /// A list of blue chickens to place in the coop.
        /// </summary>
        public List<Animal>? BlueChickens = null;

        /// <summary>
        /// A list of brown chickens to place in the coop.
        /// </summary>
        public List<Animal>? BrownChickens = null;

        /// <summary>
        /// A list of white chickens to place in the coop.
        /// </summary>
        public List<Animal>? WhiteChickens = null;
    }
}
