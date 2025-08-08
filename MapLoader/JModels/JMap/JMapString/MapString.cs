namespace MapLoader.JModels.JMap.JMapString
{
    /// <summary>
    /// Represents a string embedded in the game's <c>StringsFromMaps</c>.
    /// </summary>
    internal class MapString : JModel
    {
        /// <summary>
        /// The string key.
        /// </summary>
        public object? Key = null;

        /// <summary>
        /// The string itself.
        /// </summary>
        public object? Value = null;
    }
}
