using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JFarm;
using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents configuration for placing buildings.
    /// </summary>
    /// <remarks>Used by <see cref="Farm"/>.</remarks>
    internal class PlaceBuildings : JModel
    {
        /// <summary>
        /// Whether to skip the "Raising Animals" quest.
        /// </summary>
        public object? SkipRaisingAnimalsQuest = null;

        /// <summary>
        /// Barns to place on the farm.
        /// </summary>
        public List<Barn>? Barns = null;

        /// <summary>
        /// Big barns to place on the farm.
        /// </summary>
        public List<BigBarn>? BigBarns = null;

        /// <summary>
        /// Deluxe barns to place on the farm.
        /// </summary>
        public List<DeluxeBarn>? DeluxeBarns = null;

        /// <summary>
        /// Coops to place on the farm.
        /// </summary>
        public List<Coop>? Coops = null;

        /// <summary>
        /// Big coops to place on the farm.
        /// </summary>
        public List<BigCoop>? BigCoops = null;

        /// <summary>
        /// Deluxe coops to place on the farm.
        /// </summary>
        public List<DeluxeCoop>? DeluxeCoops = null;

        /// <summary>
        /// Fish ponds to place on the farm.
        /// </summary>
        public List<FishPond>? FishPonds = null;

        /// <summary>
        /// Mills to place on the farm.
        /// </summary>
        public List<Location>? Mills = null;

        /// <summary>
        /// Sheds to place on the farm.
        /// </summary>
        public List<Location>? Sheds = null;

        /// <summary>
        /// Big sheds to place on the farm.
        /// </summary>
        public List<Location>? BigSheds = null;

        /// <summary>
        /// Silos to place on the farm.
        /// </summary>
        public List<Location>? Silos = null;

        /// <summary>
        /// Slime hutches to place on the farm.
        /// </summary>
        public List<SlimeHutch>? SlimeHutches = null;

        /// <summary>
        /// The location of a stable to place on the farm.
        /// </summary>
        public Location? Stable = null;

        /// <summary>
        /// Wells to place on the farm.
        /// </summary>
        public List<Location>? Wells = null;

        /// <summary>
        /// The location of an earth obelisk to place on the farm.
        /// </summary>
        public Location? EarthObelisk = null;

        /// <summary>
        /// The location of an earth obelisk to place on the farm.
        /// </summary>
        public Location? WaterObelisk = null;

        /// <summary>
        /// The location of an earth obelisk to place on the farm.
        /// </summary>
        public Location? DesertObelisk = null;

        /// <summary>
        /// The location of an earth obelisk to place on the farm.
        /// </summary>
        public Location? IslandObelisk = null;

        /// <summary>
        /// Junimo huts to place on the farm.
        /// </summary>
        public List<Location>? JunimoHuts = null;

        /// <summary>
        /// The location of a gold clock to place on the farm.
        /// </summary>
        public Location? GoldClock = null;
    }
}
