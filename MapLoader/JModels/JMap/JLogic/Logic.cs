using MapLoader.JModels;
using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JLogic
{
    /// <summary>
    /// Represents map logic configuration.
    /// </summary>
    internal class Logic : JModel
    {
        /// <summary>
        /// Whether casks can be placed on the map.
        /// </summary>
        public object? Caskable = null;

        /// <summary>
        /// Whether to keep the player centered in the viewport.
        /// </summary>
        public object? KeepPlayerCentered = null;

        /// <summary>
        /// Whether to mark the map as safe for passing out with no penalty.
        /// </summary>
        public object? PassOutSafe = null;

        /// <summary>
        /// Defines the region of the map that will be used for screenshots.
        /// </summary>
        public Rectangle? ScreenshotRegion = null;

        /// <summary>
        /// Defines the region of the map to which to confine the viewport.
        /// </summary>
        public Rectangle? ViewportClamp = null;
    }
}
