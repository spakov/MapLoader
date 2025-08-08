using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JMap.JOutdoors;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JDailyStumps
{
    /// <summary>
    /// Represents daily stump spawn properties for an outdoor map.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class DailyStumps : JModel
    {
        /// <summary>
        /// Whether to append stumps to the existing <c>Stumps</c> map property
        /// or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// The locations of the stump spawn, corresponding to the game's
        /// <c>Stumps</c> map property.
        /// </summary>
        public List<Location>? At = null;
    }
}
