using MapLoader.JModels;

namespace MapLoader.JModels.JFarmhouse.JGift
{
    /// <summary>
    /// Represents an item in the farmhouse starter gift.
    /// </summary>
    /// <remarks>Used by <see cref="Gift"/>.</remarks>
    internal class Item : JModel
    {
        /// <summary>
        /// The game's item name or ID.
        /// </summary>
        public object? GameItem = null;

        /// <summary>
        /// The number of items to include.
        /// </summary>
        public object? Count = null;
    }
}
