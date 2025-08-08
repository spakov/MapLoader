using MapLoader.JModels;
using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JFarmhouse.JPlaceFurniture
{
    /// <summary>
    /// Represents a piece of furniture.
    /// </summary>
    internal class Piece : JModel
    {
        /// <summary>
        /// The game's furniture name or ID.
        /// </summary>
        public object? GameItem = null;

        /// <summary>
        /// The location in the farmhouse to place this piece of furniture.
        /// </summary>
        public Location? At = null;

        /// <summary>
        /// The number of rotations to apply to the furniture before placing.
        /// </summary>
        public object? Rotations = null;

        /// <summary>
        /// A piece of furniture being held by this piece (e.g., a plant on a
        /// table).
        /// </summary>
        /// <remarks>Only usable one level deep.</remarks>
        public Piece? Holding = null;
    }
}
