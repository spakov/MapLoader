using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JGroundItems
{
    /// <summary>
    /// Represents a ground item.
    /// </summary>
    internal class Item : JModel
    {
        /// <summary>
        /// The game's item name or ID.
        /// </summary>
        public object? GameItem = null;

        /// <summary>
        /// The percent chance that this item should spawn, if selected.
        /// </summary>
        public object? Chance = null;
    }
}
