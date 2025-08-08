using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JIndoors.JLighting
{
    /// <summary>
    /// Represents indoors window lights configuration.
    /// </summary>
    internal class WindowLights : JModel
    {
        /// <summary>
        /// Whether to append items to the existing <c>WindowLight</c> map
        /// property or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// Tiles to which to apply window lighting.
        /// </summary>
        public List<WindowLightTile>? WindowLightTiles = null;
    }
}
