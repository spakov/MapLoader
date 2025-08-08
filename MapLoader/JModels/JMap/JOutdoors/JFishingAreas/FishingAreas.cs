using MapLoader.JModels.JCommon;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JFishingAreas
{
    /// <summary>
    /// Represents fishing settings.
    /// </summary>
    internal class FishingAreas : JModel
    {
        /// <summary>
        /// Default fishing area type.
        /// </summary>
        public object? DefaultType = null;

        /// <summary>
        /// The chance to catch junk in a crab pot.
        /// </summary>
        public object? CrabPotJunkChance = null;

        /// <summary>
        /// Whether to make Ocean tropical.
        /// </summary>
        public object? MakeOceanTropical = null;

        /// <summary>
        /// Desert fishing areas.
        /// </summary>
        public List<Rectangle>? DesertFish = null;

        /// <summary>
        /// Lake fishing areas.
        /// </summary>
        public List<Rectangle>? LakeFish = null;

        /// <summary>
        /// Ocean fishing areas.
        /// </summary>
        public List<Rectangle>? OceanFish = null;

        /// <summary>
        /// Pond fishing areas.
        /// </summary>
        public List<Rectangle>? PondFish = null;

        /// <summary>
        /// River fishing areas.
        /// </summary>
        public List<Rectangle>? RiverFish = null;

        /// <summary>
        /// Tropical freshwater fishing areas.
        /// </summary>
        public List<Rectangle>? TropicalFish = null;
    }
}
