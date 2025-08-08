using MapLoader.JModels;
using MapLoader.JModels.JMap.JOutdoors;

namespace MapLoader.JModels.JMap.JOutdoors.JDebris
{
    /// <summary>
    /// Represents debris spawn properties for an outdoor map.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class Debris : JModel
    {
        /// <summary>
        /// Whether to disable weeds entirely, corresponding to the
        /// game's <c>SpawnDebrisOnNewMonth</c> map property.
        /// </summary>
        public object? SpawnOnNewMonth = null;

        /// <summary>
        /// The minimum number of weeds to spawn every day, corresponding to
        /// the game's <c>MinDailyWeeds</c> <c>Data/Locations</c> property.
        /// </summary>
        public object? SpawnOnNewYear = null;
    }
}
