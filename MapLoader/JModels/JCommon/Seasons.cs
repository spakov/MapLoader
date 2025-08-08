using MapLoader.JModels;

namespace MapLoader.JModels.JCommon
{
    /// <summary>
    /// Represents seasons.
    /// </summary>
    /// <remarks>Used by many <see cref="JModel"/>s.</remarks>
    internal class Seasons : JModel
    {
        /// <summary>
        /// Spring.
        /// </summary>
        public object? Spring = null;

        /// <summary>
        /// Summer.
        /// </summary>
        public object? Summer = null;

        /// <summary>
        /// Fall.
        /// </summary>
        public object? Fall = null;

        /// <summary>
        /// Winter.
        /// </summary>
        public object? Winter = null;
    }
}
