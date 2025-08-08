using MapLoader.JModels;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JLamps
{
    /// <summary>
    /// Represents map lamp tile settings.
    /// </summary>
    internal class Lamps : JModel
    {
        /// <summary>
        /// Whether to append day-night to the existing <c>DayTiles</c>,
        /// <c>NightTiles</c>, and <c>Light</c> map properties or to overwrite
        /// them entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// List of map lamp tiles.
        /// </summary>
        public List<LampTile>? LampTiles = null;
    }
}
