using MapLoader.JModels;
using MapLoader.JModels.JFarmhouse;
using System.Collections.Generic;

namespace MapLoader.JModels.JFarmhouse.JPlaceFurniture
{
    /// <summary>
    /// Represents the farmhouse's starting furniture, corresponding to the
    /// game's <c>FarmHouseFurniture</c> map property.
    /// </summary>
    /// <remarks>Used by <see cref="Farmhouse"/>.</remarks>
    internal class PlaceFurniture : JModel
    {
        /// <summary>
        /// Whether to append furniture to the existing
        /// <c>FarmHouseFurniture</c> map property or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to
        /// <see cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// The pieces of furniture to place in the farmhouse.
        /// </summary>
        public List<Piece>? Pieces = null;
    }
}
