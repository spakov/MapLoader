using MapLoader.Exceptions;
using MapLoader.Fields.Exceptions.Internal;
using StardewModdingAPI;
using System;
using System.Collections.Generic;

namespace MapLoader.Fields.Enums
{
    /// <summary>
    /// A null enumerator, used in place of <c>null</c>.
    /// </summary>
    internal enum NullEnum
    {
        Null
    }

    /// <summary>
    /// Represents whether to append to a list or replace items in the list.
    /// </summary>
    internal enum AppendMode
    {
        Append,
        Replace
    }

    /// <summary>
    /// Represents the game's fence types.
    /// </summary>
    internal enum FenceType
    {
        HardwoodFence = 298,
        WoodFence = 322,
        StoneFence,
        IronFence,
        Gate
    }

    /// <summary>
    /// Represents the types of fishing areas used by the mod.
    /// </summary>
    internal enum FishingAreaType
    {
        DesertFish,
        LakeFish,
        OceanFish,
        PondFish,
        RiverFish,
        TropicalFish
    }

    /// <summary>
    /// Represents the game's light types.
    /// </summary>
    internal enum LightType
    {
        Lantern = 1,
        Window,
        Sconce = 4,
        Cauldron,
        IndoorWindow,
        Projector,
        FishTank,
        WinterTownTreeLights,
        Pinpoint
    }

    /// <summary>
    /// Represents grass spawn modes for the new year.
    /// </summary>
    /// <remarks>Intended to correspond to the game's
    /// <c>SpawnGrassFromPathsOnNewYear</c> and
    /// <c>SpawnRandomGrassOnNewYear</c> map properties.</remarks>
    internal enum NewYearSpawnMode
    {
        Paths,
        Random
    }

    /// <summary>
    /// Represents game seasons.
    /// </summary>
    internal enum Season
    {
        Spring,
        Summer,
        Fall,
        Winter
    }

    /// <summary>
    /// Represents slime sexes.
    /// </summary>
    internal enum Sex
    {
        Female,
        Male
    }

    /// <summary>
    /// Represents game tree types.
    /// </summary>
    internal enum TreeType
    {
        OakTree,
        MapleTree,
        PineTree,
        PalmTree = 5,
        MushroomTree,
        MahoganyTree
    }

    /// <summary>
    /// Implements helper methods to support the implementation of the
    /// <see cref="Fields.Schema.ValidChoices"/> property.
    /// </summary>
    internal static class ValidChoices
    {
        /// <summary>
        /// Returns the <see cref="ITranslationHelper"/> JSON key associated
        /// with documentation of each enum.
        /// </summary>
        /// <param name="enum">The type of the <see cref="Enum"/> for which to
        /// return an associated documentation key.</param>
        /// <returns>Documentation key.</returns>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        public static string DocKey(Type @enum)
        {
            return @enum.Equals(typeof(AppendMode))
                ? "valid-choices.append-mode"
                : @enum.Equals(typeof(FenceType))
                    ? "valid-choices.fence-type"
                    : @enum.Equals(typeof(FishingAreaType))
                        ? "valid-choices.fishing-area-type"
                        : @enum.Equals(typeof(LightType))
                            ? "valid-choices.light-type"
                            : @enum.Equals(typeof(NewYearSpawnMode))
                                ? "valid-choices.new-year-spawn-mode"
                                : @enum.Equals(typeof(Season))
                                    ? "valid-choices.season"
                                    : @enum.Equals(typeof(Sex))
                                        ? "valid-choices.sex"
                                        : @enum.Equals(typeof(TreeType))
                                            ? "valid-choices.tree-type"
                                            : throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, @enum.Name);
        }

        /// <summary>
        /// Enumerates each member of an <see cref="Enum"/> as string values
        /// formatted suitably for use in configuration files.
        /// </summary>
        /// <param name="enum">The type of the <see cref="Enum"/> to
        /// enumerate.</param>
        /// <returns>Formatted enumeration.</returns>
        public static string PrettyPrint(Type @enum)
        {
            List<string> prettyPrint = new();

            foreach (Enum member in Enum.GetValues(@enum))
            {
                prettyPrint.Add($"'{member}'");
            }

            if (prettyPrint.Count > 2)
            {
                for (int i = 0; i < prettyPrint.Count - 1; i++)
                {
                    prettyPrint[i] = $"{prettyPrint[i]},";
                }
            }

            if (prettyPrint.Count > 1)
            {
                prettyPrint.Insert(prettyPrint.Count - 1, I18n.Strings_Or());
            }

            return string.Join(' ', prettyPrint);
        }
    }
}
