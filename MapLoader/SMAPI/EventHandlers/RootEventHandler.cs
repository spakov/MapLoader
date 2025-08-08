using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.SMAPI.ContentPacks;
using MapLoader.SMAPI.EventFilters;
using MapLoader.SMAPI.EventHandlers.FarmEventHandlers;
using MapLoader.SMAPI.EventHandlers.FarmhouseEventHandlers;
using MapLoader.SMAPI.EventHandlers.MapEventHandlers;
using StardewValley;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MapLoader.SMAPI.EventHandlers
{
    /// <summary>
    /// The root <see cref="EventHandler"/>.
    /// </summary>
    internal class RootEventHandler : EventHandler
    {
        private readonly MapEventHandler _mapEventHandler;
        private readonly FarmEventHandler? _farmEventHandler;
        private readonly FarmhouseEventHandler? _farmhouseEventHandler;

        private readonly Dictionary<EventFilter, Action<EventArgs?>> _dispatches;

        /// <summary>
        /// Registers an event handler to which to dispatch <see
        /// cref="EventArgs"/> if <paramref name="eventFilter"/> matches.
        /// </summary>
        /// <param name="eventFilter">An <see cref="EventFilter"/> to compare
        /// against the event to determine whether the event should be
        /// dispatched.</param>
        /// <param name="dispatch">An <see cref="Action{T}"/> to invoke, where
        /// <c>T</c> is the event's <see cref="EventArgs"/>, if
        /// applicable.</param>
        public void Dispatch(EventFilter eventFilter, Action<EventArgs?> dispatch) => _dispatches[eventFilter] = dispatch;

        /// <summary>
        /// Initializes a <see cref="RootEventHandler"/>.
        /// </summary>
        /// <param name="contentPack">The <see cref="ContentPack"/> associated with
        /// this <see cref="RootEventHandler"/>.</param>
        public RootEventHandler(ContentPack contentPack) : base(contentPack, Criticality.ModBreaking)
        {
            _dispatches = new();

            _mapEventHandler = new(
                this,
                Data.Has(".Farm")
                    ? $"Farm"
                    : ContentPack.Key
            );

            if (Data.Has(".Farm"))
            {
                _farmEventHandler = new(
                    this,
                    "Farm"
                );

                if (Data.Has(".Farmhouse"))
                {
                    _farmhouseEventHandler = new(
                        this,
                        _mapEventHandler,
                        "FarmHouse"
                    );

                    Dispatch(
                        new SaveCreatingEventFilter(),
                        _ =>
                        {
                            if (Data.Has(".Farmhouse") == true && Game1.GetFarmTypeID().Equals(ContentPack.Key))
                            {
                                _farmhouseEventHandler!.FinalizeFarmhouse();
                            }
                        }
                    );
                }
            }
        }

        /// <summary>
        /// Handles an event by checking whether the <see cref="EventFilter"/>
        /// defined in <see cref="Dispatch"/> matches the event, invoking the
        /// defined <see cref="Action{T}"/> defined with <paramref
        /// name="eventArgs"/> if so.
        /// </summary>
        /// <param name="eventType"><inheritdoc cref="ContentPack.Handle"
        /// path="/param[@name='eventType']"/></param>
        /// <param name="eventArgs"><inheritdoc cref="ContentPack.Handle"
        /// path="/param[@name='eventArgs']"/></param>
        public void Handle(EventType eventType, EventArgs? eventArgs = null)
        {
            // We do this as a for loop since the dictionary grows while
            // dispatching
            for (int i = 0; i < _dispatches.Count; i++)
            {
                if (_dispatches.Keys.ToList()[i].Matches(eventType, eventArgs))
                {
                    _dispatches.Values.ToList()[i](eventArgs);
                }
            }
        }

        /// <summary>
        /// Returns a <see cref="HashSet{T}"/> containing all asset keys that
        /// are dispatched by this <see cref="RootEventHandler"/>.
        /// </summary>
        /// <returns>Asset keys.</returns>
        public HashSet<string> DispatchAssetKeys()
        {
            HashSet<string> dispatchAssetKeys = new();

            foreach (EventFilter eventFilter in _dispatches.Keys.ToList())
            {
                if (eventFilter is AssetRequestedEventFilter assetRequestedEventFilter)
                {
                    dispatchAssetKeys.Add(assetRequestedEventFilter.AssetKey);
                }
            }

            return dispatchAssetKeys;
        }
    }
}
