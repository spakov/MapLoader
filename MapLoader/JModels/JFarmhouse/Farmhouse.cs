using MapLoader.JModels.JFarmhouse.JDecor;
using MapLoader.JModels.JFarmhouse.JGift;
using MapLoader.JModels.JFarmhouse.JPlaceFurniture;

namespace MapLoader.JModels.JFarmhouse
{
    /// <summary>
    /// Represents the farmhouse.
    /// </summary>
    /// <remarks>This is a root <see cref="JModel"/>.</remarks>
    internal class Farmhouse : JModel
    {
        /// <summary>
        /// Whether to inherit music settings from the map.
        /// </summary>
        public object? UseMapMusic = null;

        /// <summary>
        /// The farmhouse's decor.
        /// </summary>
        public Decor? Decor = null;

        /// <summary>
        /// The farmhouse's starter gift.
        /// </summary>
        public Gift? Gift = null;

        /// <summary>
        /// The starting furniture placed in the farmhouse.
        /// </summary>
        public PlaceFurniture? PlaceFurniture = null;
    }
}
