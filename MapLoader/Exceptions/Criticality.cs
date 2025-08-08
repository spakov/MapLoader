namespace MapLoader.Exceptions
{
    /// <summary>
    /// The criticality of an exception.
    /// </summary>
    public enum Criticality
    {
        /// <summary>
        /// A non-breaking error.
        /// </summary>
        NonBreaking,

        /// <summary>
        /// A farmhouse-breaking error.
        /// </summary>
        FarmhouseBreaking,

        /// <summary>
        /// A farm-breaking error.
        /// </summary>
        FarmBreaking,

        /// <summary>
        /// A map-breaking error.
        /// </summary>
        MapBreaking,

        /// <summary>
        /// A mod-breaking error.
        /// </summary>
        ModBreaking
    }
}
