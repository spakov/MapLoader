using MapLoader.JModels;

namespace MapLoader.JModels.JCommon
{
    /// <summary>
    /// Represents an integer range.
    /// </summary>
    /// <remarks>Used by many <see cref="JModel"/>s.</remarks>
    internal class Range : JModel
    {
        /// <summary>
        /// The minimum value of the Range.
        /// </summary>
        public object? Minimum = null;

        /// <summary>
        /// The maximum value of the Range.
        /// </summary>
        public object? Maximum = null;
    }
}
