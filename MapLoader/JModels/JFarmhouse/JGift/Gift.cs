using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using MapLoader.JModels.JFarmhouse;
using System.Collections.Generic;

namespace MapLoader.JModels.JFarmhouse.JGift
{
    /// <summary>
    /// Represents the farmhouse's starter gift, corresponding to the game's
    /// <c>FarmHouseStarterGift</c> map property.
    /// </summary>
    /// <remarks>Used by <see cref="Farmhouse"/>.</remarks>
    internal class Gift : JModel
    {
        /// <summary>
        /// The location of the starter gift within the farmhouse.
        /// </summary>
        public Location? At = null;

        /// <summary>
        /// Whether to append items to the existing <c>FarmHouseStarterGift</c>
        /// map property or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// Items to include in the starter gift.
        /// </summary>
        public List<Item>? Items = null;
    }
}
