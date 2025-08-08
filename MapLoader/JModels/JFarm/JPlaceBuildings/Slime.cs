using MapLoader.JModels;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a slime to place in a hutch.
    /// </summary>
    internal class Slime : JModel
    {
        /// <summary>
        /// The slime's sex.
        /// </summary>
        /// <remarks>Corresponds to <see cref="Fields.Enums.Sex"/>.</remarks>
        public object? Sex = null;

        /// <summary>
        /// Whether the slime should be first generation.
        /// </summary>
        public object? FirstGeneration = null;

        /// <summary>
        /// Whether to force the slime to be special.
        /// </summary>
        public object? ForceSpecial = null;
    }
}
