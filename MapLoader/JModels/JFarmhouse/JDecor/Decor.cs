using MapLoader.JModels;
using MapLoader.JModels.JFarmhouse;

namespace MapLoader.JModels.JFarmhouse.JDecor
{
    /// <summary>
    /// Represents configuration of farmhouse decor.
    /// </summary>
    /// <remarks>Used by <see cref="Farmhouse"/>.</remarks>
    internal class Decor : JModel
    {
        /// <summary>
        /// The index of the flooring in the <c>Maps/walls_and_floors</c>
        /// tilesheet to use to set the farmhouse's flooring, corresponding to
        /// the game's <c>FarmHouseFlooring</c> map property.
        /// </summary>
        public object? Flooring = null;

        /// <summary>
        /// The index of the wallpaper in the <c>Maps/walls_and_floors</c>
        /// tilesheet to use to set the farmhouse's flooring, corresponding to
        /// the game's <c>FarmHouseWallpaper</c> map property.
        /// </summary>
        public object? Wallpaper = null;
    }
}
