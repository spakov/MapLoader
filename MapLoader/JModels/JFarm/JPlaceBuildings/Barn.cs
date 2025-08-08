using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a barn to place on the farm.
    /// </summary>
    internal class Barn : AnimalBuilding
    {
        /// <summary>
        /// A list of brown cows to place in the barn.
        /// </summary>
        public List<Animal>? BrownCows = null;

        /// <summary>
        /// A list of ostriches to place in the barn.
        /// </summary>
        public List<Animal>? Ostriches = null;

        /// <summary>
        /// A list of white cows to place in the barn.
        /// </summary>
        public List<Animal>? WhiteCows = null;
    }
}
