using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JMap.JGame;
using MapLoader.JModels.JMap.JGroundItems;
using MapLoader.JModels.JMap.JIndoors;
using MapLoader.JModels.JMap.JLamps;
using MapLoader.JModels.JMap.JLogic;
using MapLoader.JModels.JMap.JMapString;
using MapLoader.JModels.JMap.JMusic;
using MapLoader.JModels.JMap.JOutdoors;
using MapLoader.JModels.JMap.JOverrides;
using MapLoader.JModels.JMap.JWarps;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap
{
    /// <summary>
    /// Represents the map.
    /// </summary>
    /// <remarks>This is a root <see cref="JModel"/>.</remarks>
    internal class Map : JModel
    {
        /// <summary>
        /// The name of the location, used in the game's <c>Data/Locations</c>
        /// asset (key <c>DisplayName</c>).
        /// </summary>
        /// <remarks>Ignored if a farm is defined, since the corresponding
        /// <c>Data/Locations</c> entry is set to refer to the <c>FarmName</c>
        /// instead.</remarks>
        public object? Name = null;

        /// <summary>
        /// The name of the map (.tmx) file, used as the game's
        /// <c>Maps/[mod_id]</c> asset.
        /// </summary>
        public object? MapFile = null;

        /// <summary>
        /// The default entry point for the map.
        /// </summary>
        public Location? DefaultEntryPoint = null;

        /// <summary>
        /// Game settings applicable while this map is in use.
        /// </summary>
        public Game? Game = null;

        /// <summary>
        /// Ground items configuration.
        /// </summary>
        public List<GroundItem>? GroundItems = null;

        /// <summary>
        /// Indoors location configuration.
        /// </summary>
        public Indoors? Indoors = null;

        /// <summary>
        /// Lamp settings.
        /// </summary>
        public Lamps? Lamps = null;

        /// <summary>
        /// Map logic settings.
        /// </summary>
        public Logic? Logic = null;

        /// <summary>
        /// Music settings.
        /// </summary>
        public Music? Music = null;

        /// <summary>
        /// Outdoors location configuration.
        /// </summary>
        public Outdoors? Outdoors = null;

        /// <summary>
        /// Map overrides configuration.
        /// </summary>
        public Overrides? Overrides = null;

        /// <summary>
        /// A list of strings to embed in <c>StringsFromMaps</c>.
        /// </summary>
        public List<MapString>? Strings = null;

        /// <summary>
        /// Warp settings.
        /// </summary>
        public Warps? Warps = null;
    }
}
