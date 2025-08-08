using StardewModdingAPI.Events;
using System;

namespace MapLoader.SMAPI.EventFilters
{
    /// <summary>
    /// A filter to match <see cref="EventType.AssetRequested"/> events.
    /// </summary>
    internal class AssetRequestedEventFilter : EventFilter
    {
        private readonly string _assetKey;

        /// <summary>
        /// The asset key associated with this <see
        /// cref="AssetRequestedEventFilter"/>.
        /// </summary>
        public string AssetKey => _assetKey;

        /// <summary>
        /// Initializes a <see cref="AssetRequestedEventFilter"/>.
        /// </summary>
        /// <param name="assetKey"><inheritdoc cref="AssetKey"
        /// path="/summary"/></param>
        public AssetRequestedEventFilter(string assetKey) : base(EventType.AssetRequested)
        {
            _assetKey = assetKey;
        }

        /// <inheritdoc cref="EventFilter.Matches"/>
        public override bool Matches(EventType eventType, EventArgs? eventArgs = null)
        {
            if (!base.Matches(eventType, eventArgs))
            {
                return false;
            }

            if (eventArgs is AssetRequestedEventArgs assetRequestedEventArgs)
            {
                if (assetRequestedEventArgs.NameWithoutLocale.IsEquivalentTo(_assetKey))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
