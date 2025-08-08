using MapLoader.JModels;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JWarps
{
    /// <summary>
    /// Represents map warp settings.
    /// </summary>
    internal class Warps : JModel
    {
        /// <summary>
        /// Whether to append warps to the existing <c>Warp</c> map property or to
        /// overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// List of map warps.
        /// </summary>
        public List<WarpLocation>? WarpLocations = null;
    }
}
