using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JLamps
{
    /// <summary>
    /// Represents day-night tiles on the map.
    /// </summary>
    internal class LampTile : JModel
    {
        /// <summary>
        /// The map layer on which the lamp occurs.
        /// </summary>
        public object? Layer = null;

        /// <summary>
        /// The <see cref="Location"/> of the lamp on the map.
        /// </summary>
        public Location? At = null;

        /// <summary>
        /// The day and night tile IDs associated with the lamp.
        /// </summary>
        public TileID? TileID = null;

        /// <summary>
        /// The type of light to emit at night.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.LightType"/>.</remarks>
        public object? LightType = null;
    }
}
