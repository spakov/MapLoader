using StardewModdingAPI;
using System;

namespace MapLoader.Fields
{
    /// <summary>
    /// A collection of properties defining a <see cref="Field"/>'s schema.
    /// </summary>
    internal class Schema
    {
        /// <summary>
        /// Whether or not the Field is required.
        /// </summary>
        public bool IsRequired { get; init; }

        /// <summary>
        /// Whether or not this Field is a prototype.
        /// </summary>
        /// <remarks>Prototypes are used to generate the configuration
        /// schema.</remarks>
        public bool IsPrototype { get; set; }

        /// <summary>
        /// The <see cref="ITranslationHelper"/> JSON key associated with
        /// the Field.
        /// </summary>
        public string? DocKey { get; init; }

        // TODO: a few more restrictions with this to make life easier for JSON
        // Schema:
        //   - Must be !Required
        //   - Same goes for Models.Schema
        //   - Algorithm idea for (a, b, c):
        //     - if:
        //       - required: a
        //     - then:
        //       - not required: b, c
        //     - if:
        //       - required: b
        //     - then:
        //       - not required: a, c
        //     - if:
        //       - required: c
        //     - then:
        //       - not required: a, b
        /// <summary>
        /// If other Fields in the same Model have the same <see
        /// cref="MutexKey"/>, only one can be configured.
        /// </summary>
        public string? MutexKey { get; init; }

        /// <summary>
        /// The default value for the Field.
        /// </summary>
        /// <remarks>
        /// <para>Required for Fields with <see cref="IsRequired"/> set to
        /// <c>false</c> and cannot be set for Fields with <see
        /// cref="IsRequired"/> set to <c>true</c>.</para>
        /// <para>Used as the value of a prototype field.</para>
        /// </remarks>
        public object? DefaultValue { get; init; }

        /// <summary>
        /// Whether or not the Field's value represents the name of a file.
        /// </summary>
        /// <remarks>Only applicable for <see cref="string"/> Fields. Mutually
        /// exclusive with <see cref="IsAudioCue"/> and <see
        /// cref="ItemType"/>.</remarks>
        public bool IsFile { get; init; }

        /// <summary>
        /// Whether or not the Field's value represents an audio cue.
        /// </summary>
        /// <remarks>Only applicable for <see cref="string"/> Fields. Mutually
        /// exclusive with <see cref="IsFile"/> and <see
        /// cref="ItemType"/>.</remarks>
        public bool IsAudioCue { get; init; }

        /// <summary>
        /// A validator for the case in which a Field's value represents a game
        /// item ID.
        /// </summary>
        /// <remarks>Only valid for <see cref="string"/> Fields. Mutually
        /// exclusive with <see cref="IsFile"/> and <see
        /// cref="IsAudioCue"/>.</remarks>
        public ItemType? ItemType { get; init; }

        /// <summary>
        /// A string of characters that cannot occur in the Field's value.
        /// </summary>
        /// <remarks>Only valid for <see cref="string"/> Fields.</remarks>
        public string? IllegalCharacters { get; init; }

        /// <summary>
        /// The type of an <see cref="Enum"/> enumerating valid values for the
        /// Field.
        /// </summary>
        /// <seealso cref="Enums.ValidChoices"/>
        /// <remarks>Required for <see cref="Enum"/> Fields and invalid for all
        /// others.</remarks>
        public Type? ValidChoices { get; init; }

        /// <summary>
        /// The lowest acceptable value of the Field.
        /// </summary>
        /// <remarks>Only valid for <see cref="int"/> Fields.</remarks>
        public int? MinimumValue { get; init; }

        /// <summary>
        /// The highest acceptable value of the Field.
        /// </summary>
        /// <remarks>Only valid for <see cref="int"/> Fields.</remarks>
        public int? MaximumValue { get; init; }

        /// <summary>
        /// Sets of illegal characters that are useful in <see
        /// cref="Models.Model.AddField"/> for <see cref="string"/> Fields.
        /// </summary>
        internal static class IllegalCharacterPrototypes
        {
            /// <summary>
            /// Illegal characters in a farm type.
            /// </summary>
            public static string FarmType => "_";

            /// <summary>
            /// Illegal characters in an item ID.
            /// </summary>
            public static string ItemID => "( )";

            /// <summary>
            /// Illegal characters in a map property.
            /// </summary>
            public static string MapProperty => " ";
        }
    }

    internal enum ItemType
    {
        Qualified = -1,
        Object,
        BigCraftable,
        Boots,
        Furniture,
        Hat,
        Mannequin,
        Pants,
        Shirt,
        Tool,
        Trinket,
        Wallpaper,
        Flooring,
        Weapon
    }
}
