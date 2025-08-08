using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JFarm;

namespace MapLoader.JModels.JFarm.JBuildings
{
    /// <summary>
    /// Represents configuration for farm building locations.
    /// </summary>
    /// <remarks>Used by <see cref="Farm"/>.</remarks>
    internal class Buildings : JModel
    {
        /// <summary>
        /// The location of the farmhouse, which corresponds to the game's
        /// <c>FarmHouseEntry</c> map property.
        /// </summary>
        /// <remarks>This location refers to the tile outside the front door of
        /// the farmhouse, not the top-left corner.</remarks>
        public Location? Farmhouse = null;

        /// <summary>
        /// The location of Grandpa's Shrine, which corresponds to the game's
        /// <c>GrandpaShrineLocation</c> map property.
        /// </summary>
        public Location? GrandpaShrine = null;

        /// <summary>
        /// The location of the greenhouse, which corresponds to the game's
        /// <c>GreenhouseLocation</c> map property.
        /// </summary>
        public Location? Greenhouse = null;

        /// <summary>
        /// The location of the pet bowl, which corresponds to the game's
        /// <c>PetBowlLocation</c> map property.
        /// </summary>
        public Location? PetBowl = null;

        /// <summary>
        /// The location of the shipping bin, which corresponds to the game's
        /// <c>ShippingBinLocation</c> map property.
        /// </summary>
        public Location? ShippingBin = null;

        /// <summary>
        /// The location of the spouse area, which corresponds to the game's
        /// <c>SpouseAreaLocation</c> map property.
        /// </summary>
        public Location? SpouseArea = null;
    }
}
