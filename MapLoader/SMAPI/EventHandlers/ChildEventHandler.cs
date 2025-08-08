using MapLoader.Exceptions;
using MapLoader.SMAPI.ContentPacks;
using MapLoader.SMAPI.EventFilters;
using MapLoader.SMAPI.EventHandlers.Exceptions;
using StardewValley;
using System;

namespace MapLoader.SMAPI.EventHandlers
{
    /// <summary>
    /// An non-root <see cref="EventHandler"/>.
    /// </summary>
    /// <remarks>Has an associated <see
    /// cref="StardewValley.GameLocation"/>.</remarks>
    internal class ChildEventHandler : EventHandler
    {
        private readonly RootEventHandler _rootEventHandler;
        private readonly string _gameLocationKey;
        private readonly Lazy<GameLocation> _gameLocation;

        /// <summary>
        /// The <see cref="StardewValley.GameLocation"/> associated with this
        /// event handler.
        /// </summary>
        protected GameLocation GameLocation => _gameLocation.Value;

        /// <summary>
        /// The game name of <see cref="GameLocation"/>.
        /// </summary>
        public string GameLocationKey => _gameLocationKey;

        /// <summary>
        /// The <see cref="ContentPack"/>'s <see cref="RootEventHandler"/>.
        /// </summary>
        public RootEventHandler RootEventHandler => _rootEventHandler;

        /// <inheritdoc cref="RootEventHandler.Dispatch"/>
        public void Dispatch(EventFilter eventFilter, Action<EventArgs?> dispatch) => _rootEventHandler.Dispatch(eventFilter, dispatch);

        /// <summary>
        /// Initializes a <see cref="ChildEventHandler"/>.
        /// </summary>
        /// <param name="rootEventHandler"><inheritdoc cref="RootEventHandler"
        /// path="/summary"/></param>
        /// <param name="criticality"><inheritdoc
        /// cref="EventHandler.EventHandler"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="gameLocationKey"><inheritdoc cref="GameLocationKey"
        /// path="/summary"/></param>
        public ChildEventHandler(RootEventHandler rootEventHandler, Criticality criticality, string gameLocationKey) : base(rootEventHandler.ContentPack, criticality)
        {
            _rootEventHandler = rootEventHandler;
            _gameLocationKey = gameLocationKey;
            _gameLocation = new(FindGameLocation);
        }

        /// <summary>
        /// Sets <see cref="_gameLocation"/> to the map's <see
        /// cref="GameLocation"/>.
        /// </summary>
        /// <returns>The game location.</returns>
        /// <exception cref="InternalNoGameLocationException"/>
        private GameLocation FindGameLocation()
        {
            foreach (GameLocation gameLocation in Game1.locations)
            {
                if (gameLocation.Name.Equals(_gameLocationKey))
                {
                    return gameLocation;
                }
            }

            throw new InternalNoGameLocationException(Criticality, _gameLocationKey);
        }
    }
}
