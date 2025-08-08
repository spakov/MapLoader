using MapLoader.SMAPI.ContentPacks;
using System;

namespace MapLoader.SMAPI.EventFilters
{
    /// <summary>
    /// A filter to match desired events.
    /// </summary>
    internal abstract class EventFilter
    {
        protected readonly EventType eventType;

        /// <summary>
        /// Initializes an <see cref="EventFilter"/>.
        /// </summary>
        /// <param name="eventType"></param>
        protected EventFilter(EventType eventType)
        {
            this.eventType = eventType;
        }

        /// <summary>
        /// Returns a value indicating whether an event matches this <see
        /// cref="EventFilter"/>.
        /// </summary>
        /// <param name="eventType"><inheritdoc cref="ContentPack.Handle"
        /// path="/param[@name='eventType']"/></param>
        /// <param name="eventArgs"><inheritdoc cref="ContentPack.Handle"
        /// path="/param[@name='eventArgs']"/></param>
        /// <returns><c>true</c> if the event matches or <c>false</c>
        /// otherwise.</returns>
        public virtual bool Matches(EventType eventType, EventArgs? eventArgs = null) => eventType.Equals(this.eventType);
    }
}
