using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JForage
{
    /// <summary>
    /// Represents map forage settings.
    /// </summary>
    internal class Forage : JModel
    {
        /// <summary>
        /// The minimum number of forage items to try to spawn per day.
        /// </summary>
        public object? MinimumPerDay = null;

        /// <summary>
        /// The maximum number of forage items to try to spawn per day.
        /// </summary>
        public object? MaximumPerDay = null;

        /// <summary>
        /// The maximum number of forage items to leave on the ground.
        /// </summary>
        public object? MaximumOnGround = null;

        /// <summary>
        /// List of items.
        /// </summary>
        public List<Item>? Items = null;
    }
}
