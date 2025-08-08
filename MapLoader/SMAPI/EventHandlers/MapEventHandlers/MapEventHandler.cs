using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.SMAPI.ContentPacks;
using StardewModdingAPI.Events;
using StardewValley.GameData.Locations;
using System;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Sets up the map.
    /// </summary>
    internal class MapEventHandler : ChildEventHandler
    {
        /// <inheritdoc
        /// cref="MapEventHandlers.LocationAssetEventHandler.PatchLocationMusic"/>
        public readonly Action<LocationData, Data> PatchLocationMusic;

        /// <summary>
        /// Initializes a <see cref="MapEventHandler"/>.
        /// </summary>
        /// <remarks>Intended to be invoked on <see
        /// cref="IGameLoopEvents.GameLaunched"/>.</remarks>
        /// <param name="rootEventHandler">The <see cref="ContentPack"/>'s <see
        /// cref="RootEventHandler"/>.<inheritdoc
        /// path="/param[@name='contentPack']"/></param>
        /// <param name="gameLocationKey"><inheritdoc
        /// path="/param[@name='gameLocationKey']"/></param>
        public MapEventHandler(RootEventHandler rootEventHandler, string gameLocationKey) : base(rootEventHandler, Criticality.MapBreaking, gameLocationKey)
        {
            MapAssetEventHandler mapAssetEventHandler = new(this);
            LocationAssetEventHandler locationAssetEventHandler = new(this);
            LooseSpritesAssetEventHandler looseSpritesAssetEventHandler = new(this);
            StringsAssetEventHandler stringsAssetEventHandler = new(this);
            DayStartedEventHandler dayStartedEventHandler = new(this);
            SaveCreatingEventHandler saveCreatingEventHandler = new(this);

            PatchLocationMusic = locationAssetEventHandler.PatchLocationMusic;
        }
    }
}
