namespace MapLoader.SMAPI.EventFilters
{
    /// <summary>
    /// A filter to match <see cref="EventType.SaveCreating"/> events.
    /// </summary>
    internal class SaveCreatingEventFilter : EventFilter
    {
        /// <summary>
        /// Initializes a <see cref="SaveCreatingEventFilter"/>.
        /// </summary>
        public SaveCreatingEventFilter() : base(EventType.SaveCreating)
        {
        }
    }
}
