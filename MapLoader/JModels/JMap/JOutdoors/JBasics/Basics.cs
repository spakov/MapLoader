using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JOutdoors.JBasics
{
    /// <summary>
    /// Represents basic outdoors location configuration.
    /// </summary>
    internal class Basics : JModel
    {
        /// <summary>
        /// Whether buildings can be placed in the location, corresponding to
        /// the game's <c>CanBuildHere</c> map property.
        /// </summary>
        /// <remarks>Ignored if a farm is not defined.</remarks>
        public object? Buildable = null;

        /// <summary>
        /// The chance of receiving clay when digging, corresponding to the
        /// game's relevant <c>ChanceForClay</c> entry in
        /// <c>Data/Locations</c>.
        /// </summary>
        public object? DigClayChance = null;

        /// <summary>
        /// The chance that each empty tilled dirt tile will return to untilled
        /// dirt overnight.
        /// </summary>
        public object? DirtDecayChance = null;

        /// <summary>
        /// Whether to allow giant crops to spawn, corresponding ot the game's
        /// <c>AllowGiantCrops</c> map property.
        /// </summary>
        public object? GiantCrops = null;

        /// <summary>
        /// Whether green rain spawns occur in the location, corresponding to
        /// the game's relevant <c>CanHaveGreenRainSpawns</c> entry in
        /// <c>Data/Locations</c>.
        /// </summary>
        public object? GreenRainSpawns = null;

        /// <summary>
        /// Whether crops can be planted in the location, corresponding to the
        /// game's relevant <c>CanPlantHere</c> entry in <c>Data/Locations</c>.
        /// </summary>
        public object? Plantable = null;
    }
}
