using MapLoader.Exceptions;
using MapLoader.SMAPI.ContentPacks;
using StardewModdingAPI.Events;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Sets up the farm.
    /// </summary>
    internal class FarmEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="FarmEventHandler"/>.
        /// </summary>
        /// <remarks>Intended to be invoked on <see
        /// cref="IGameLoopEvents.GameLaunched"/>, but after <see
        /// cref="MapEventHandlers.MapEventHandler"/> is initialized.</remarks>
        /// <param name="rootEventHandler">The <see cref="ContentPack"/>'s <see
        /// cref="RootEventHandler"/>.</param>
        /// <param name="gameLocationKey"><inheritdoc
        /// path="/param[@name='gameLocationKey']"/></param>
        public FarmEventHandler(RootEventHandler rootEventHandler, string gameLocationKey) : base(rootEventHandler, Criticality.FarmBreaking, gameLocationKey)
        {
            MapAssetEventHandler mapAssetEventHandler = new(this);
            LocationAssetEventHandler locationAssetEventHandler = new(this);
            AdditionalFarmsEventHandler additionalFarmsEventHandler = new(this);
            StringsAssetEventHandler stringsAssetEventHandler = new(this);
            QuestsAssetEventHandler questsAssetEventHandler = new(this);
            SaveCreatingEventHandler saveCreatingEventHandler = new(this);
        }
    }
}
