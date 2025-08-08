using MapLoader.JModels;
using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JOutdoors.JArtifactSpots
{
    /// <summary>
    /// Represents artifacts dug up from artifact spots on the map,
    /// corresponding to the entries in the <c>ArtifactSpots</c> location
    /// property.
    /// </summary>
    internal class Artifact : JModel
    {
        /// <summary>
        /// The game name or ID of the artifact.
        /// </summary>
        /// <remarks>Cannot be prefixed with "(O)".</remarks>
        public object? GameItem = null;

        /// <summary>
        /// The seasons during which this artifact should be chosen.
        /// </summary>
        public Seasons? During = null;

        /// <summary>
        /// The chance that this artifact should be chosen.
        /// </summary>
        /// <remarks>This is intended to be between 0 and 100.</remarks>
        public object? Chance = null;

        /// <summary>
        /// The size of the stack of this artifact that should be chosen.
        /// </summary>
        public Range? StackSize = null;
    }
}
