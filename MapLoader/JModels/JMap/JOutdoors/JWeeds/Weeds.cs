using MapLoader.JModels.JMap.JOutdoors;

namespace MapLoader.JModels.JMap.JOutdoors.JWeeds
{
    /// <summary>
    /// Represents weed spawn properties for an outdoor map.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class Weeds : JModel
    {
        /// <summary>
        /// Whether to disable weeds entirely, corresponding to the
        /// game's <c>SkipWeedGrowth</c> <c>Data/Locations</c> property.
        /// </summary>
        public object? Disable = null;

        /// <summary>
        /// The minimum number of weeds to spawn every day, corresponding to
        /// the game's <c>MinDailyWeeds</c> <c>Data/Locations</c> property.
        /// </summary>
        public object? MinimumPerDay = null;

        /// <summary>
        /// The maximum number of weeds to spawn every day, corresponding to
        /// the game's <c>MaxDailyWeeds</c> <c>Data/Locations</c> property.
        /// </summary>
        public object? MaximumPerDay = null;

        /// <summary>
        /// Multiply the number of weeds spawned on the first day of a year by
        /// this value, corresponding to the game's
        /// <c>FirstDayWeedMultiplier</c> <c>Data/Locations</c> property.
        /// </summary>
        public object? NewYearMultiplier = null;
    }
}
