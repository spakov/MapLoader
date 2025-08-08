using MapLoader.JModels;

namespace MapLoader.JModels.JCommon
{
    /// <summary>
    /// Represents a location, which is a pair of X and Y coordinates.
    /// </summary>
    /// <remarks>Used by many <see cref="JModel"/>s.</remarks>
    internal class Location : JModel
    {
        /// <summary>
        /// The X coordinate of the location.
        /// </summary>
        public object? X = null;

        /// <summary>
        /// The Y coordinate of the location.
        /// </summary>
        public object? Y = null;
    }
}
