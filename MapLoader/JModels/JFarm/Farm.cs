using MapLoader.JModels.JFarm.JBuildings;
using MapLoader.JModels.JFarm.JEntryPoints;
using MapLoader.JModels.JFarm.JForage;
using MapLoader.JModels.JFarm.JGame;
using MapLoader.JModels.JFarm.JPlaceBuildings;

namespace MapLoader.JModels.JFarm
{
    /// <summary>
    /// Represents the farm.
    /// </summary>
    /// <remarks>This is a root <see cref="JModel"/>.</remarks>
    internal class Farm : JModel
    {
        /// <summary>
        /// The name of the farm type, used in the game's <c>Strings/UI</c>
        /// asset.
        /// </summary>
        public object? Name = null;

        /// <summary>
        /// The farm type's description, as displayed in the new game menu, and
        /// also used in the game's <c>Strings/UI</c> asset.
        /// </summary>
        public object? Description = null;

        /// <summary>
        /// The name of the icon file associated with the farm type, used as
        /// the game's <c>Mods/[mod_id]/Icon</c> asset.
        /// </summary>
        public object? Icon = null;

        /// <summary>
        /// The name of the world map image file associated with the farm type,
        /// used as the game's <c>Mods/[mod_id]/WorldMap</c> asset.
        /// </summary>
        public object? WorldMap = null;

        /// <summary>
        /// The farm's building locations.
        /// </summary>
        public Buildings? Buildings = null;

        /// <summary>
        /// The farm's entry points.
        /// </summary>
        public EntryPoints? EntryPoints = null;

        /// <summary>
        /// The farm's forage settings.
        /// </summary>
        public Forage? Forage = null;

        /// <summary>
        /// Farm-related game settings.
        /// </summary>
        public Game? Game = null;

        /// <summary>
        /// Buildings to place on the farm.
        /// </summary>
        public PlaceBuildings? PlaceBuildings = null;
    }
}
