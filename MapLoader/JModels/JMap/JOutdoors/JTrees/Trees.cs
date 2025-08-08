using MapLoader.JModels.JCommon;
using MapLoader.JModels.JMap.JOutdoors;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JTrees
{
    /// <summary>
    /// Represents tree spawn properties for an outdoor map, corresponding to
    /// the game's <c>Trees</c> map property.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class Trees : JModel
    {
        /// <summary>
        /// Whether to append trees to the existing <c>Trees</c> map property
        /// or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// Oak tree locations.
        /// </summary>
        public List<Location>? OakTrees = null;

        /// <summary>
        /// Maple tree locations.
        /// </summary>
        public List<Location>? MapleTrees = null;

        /// <summary>
        /// Pine tree locations.
        /// </summary>
        public List<Location>? PineTrees = null;

        /// <summary>
        /// Palm tree locations.
        /// </summary>
        public List<Location>? PalmTrees = null;

        /// <summary>
        /// Mushroom tree locations.
        /// </summary>
        public List<Location>? MushroomTrees = null;

        /// <summary>
        /// Mahogany tree locations.
        /// </summary>
        public List<Location>? MahoganyTrees = null;
    }
}
