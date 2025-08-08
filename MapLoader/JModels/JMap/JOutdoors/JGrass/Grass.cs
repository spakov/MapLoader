using MapLoader.JModels.JMap.JOutdoors;

namespace MapLoader.JModels.JMap.JOutdoors.JGrass
{
    /// <summary>
    /// Represents grass spawn properties for an outdoor map.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class Grass : JModel
    {
        /// <summary>
        /// Whether the grass should spread, corresponding to the game's
        /// <c>EnableGrassSpread</c> map property.
        /// </summary>
        public object? Spread = null;

        /// <summary>
        /// Whether the grass should spread in winter, corresponding to the
        /// game's <c>AllowGrassGrowInWinter</c> map property.
        /// </summary>
        public object? SpreadInWinter = null;

        /// <summary>
        /// Whether the grass should survive when transitioning from fall to
        /// winter, corresponding to the game's
        /// <c>AllowGrassSurviveInWinter</c> map property.
        /// </summary>
        public object? SurviveInWinter = null;

        /// <summary>
        /// Whether grass should spawn only on tilesheet index 22 Paths tiles
        /// or randomly when a new year starts, corresponding to the game's
        /// <c>SpawnGrassFromPathsOnNewYear</c> and
        /// <c>SpawnRandomGrassOnNewYear</c> map properties, respectively.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.NewYearSpawnMode"/>.</remarks>
        public object? NewYearSpawnMode = null;
    }
}
