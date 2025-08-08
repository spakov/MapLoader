using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a big coop to place on the farm.
    /// </summary>
    internal class BigCoop : Coop
    {
        /// <summary>
        /// A list of dinosaurs to place in the coop.
        /// </summary>
        public List<Animal>? Dinosaurs = null;

        /// <summary>
        /// A list of ducks to place in the coop.
        /// </summary>
        public List<Animal>? Ducks = null;

        /// <summary>
        /// A list of golden chickens to place in the coop.
        /// </summary>
        public List<Animal>? GoldenChickens = null;

        /// <summary>
        /// A list of void chickens to place in the coop.
        /// </summary>
        public List<Animal>? VoidChickens = null;
    }
}
