using StardewModdingAPI;

namespace MapLoader.Models
{
    /// <summary>
    /// A collection of properties defining a <see cref="Model"/>'s schema.
    /// </summary>
    internal class Schema
    {
        /// <summary>
        /// Whether or not the Model is required.
        /// </summary>
        public bool IsRequired { get; init; }

        /// <summary>
        /// Whether or not this Model is a prototype.
        /// </summary>
        /// <remarks><inheritdoc cref="Fields.Schema.IsPrototype" /></remarks>
        public bool IsPrototype { get; set; }

        /// <summary>
        /// The <see cref="ITranslationHelper"/> JSON key associated with
        /// the Field.
        /// </summary>
        public string? DocKey { get; init; }

        /// <summary>
        /// If other Models contained by the same Model have the same <see
        /// cref="MutexKey"/> only one can be configured.
        /// </summary>
        public string? MutexKey { get; init; }
    }
}
