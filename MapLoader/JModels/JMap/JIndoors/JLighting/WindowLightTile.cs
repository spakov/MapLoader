using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JIndoors.JLighting
{
    /// <summary>
    /// Represents a window light tile on the map.
    /// </summary>
    internal class WindowLightTile : JModel
    {
        /// <summary>
        /// The tile <see cref="Location"/> on the map.
        /// </summary>
        public Location? At = null;

        /// <summary>
        /// The type of light to emit.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.LightType"/>.</remarks>
        public object? LightType = null;
    }
}
