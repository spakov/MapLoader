namespace MapLoader.SMAPI.EventFilters
{
    /// <summary>
    /// A filter to match <see cref="EventType.DayStarted"/> events.
    /// </summary>
    internal class DayStartedEventFilter : EventFilter
    {
        /// <summary>
        /// Initializes a <see cref="DayStartedEventFilter"/>.
        /// </summary>
        public DayStartedEventFilter() : base(EventType.DayStarted)
        {
        }
    }
}
