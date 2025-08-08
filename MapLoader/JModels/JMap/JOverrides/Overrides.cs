using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JOverrides
{
    /// <summary>
    /// Represents location override configuration.
    /// </summary>
    internal class Overrides : JModel
    {
        /// <summary>
        /// The season to maintain perpetually.
        /// </summary>
        public object? AlwaysSeason = null;

        /// <summary>
        /// Whether to force forage to spawn.
        /// </summary>
        public object? ForageEverywhere = null;

        /// <summary>
        /// Whether to force trees to be plantable.
        /// </summary>
        public object? TreesPlantableEverywhere = null;
    }
}
