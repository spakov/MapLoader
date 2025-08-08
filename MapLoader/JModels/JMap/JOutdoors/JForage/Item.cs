using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JOutdoors.JForage
{
    /// <summary>
    /// Represents a forage item, corresponding to the entries in the
    /// <c>Forage</c> location property.
    /// </summary>
    internal class Item : JModel
    {
        /// <summary>
        /// The game name or ID of the item.
        /// </summary>
        public object? GameItem = null;

        /// <summary>
        /// The seasons during which this item should try to spawn.
        /// </summary>
        public Seasons? During = null;

        /// <summary>
        /// The chance that this item will spawn if selected.
        /// </summary>
        /// <remarks>This is intended to be between 0 and 100.</remarks>
        public object? Chance = null;
    }
}
