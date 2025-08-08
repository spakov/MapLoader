using MapLoader.JModels;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a fish to place in a pond.
    /// </summary>
    internal class Fish : JModel
    {
        /// <summary>
        /// The game name or ID of the fish.
        /// </summary>
        public object? GameItem = null;

        /// <summary>
        /// The number of fish to add to the pond.
        /// </summary>
        public object? Count = null;
    }
}
