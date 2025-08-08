using MapLoader.JModels.JCommon;
using MapLoader.JModels.JMap.JOutdoors;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JOutdoorSounds
{
    /// <summary>
    /// Represents configuration for outdoor sounds, which corresponds to the
    /// game's <c>BrookSounds</c> map property.
    /// </summary>
    /// <remarks>Used by <see cref="Outdoors"/>.</remarks>
    internal class OutdoorSounds : JModel
    {
        /// <summary>
        /// Whether to append warps to the existing <c>BrookSounds</c> map
        /// property or to overwrite it entirely.
        /// </summary>
        /// <remarks>Corresponds to <see
        /// cref="Fields.Enums.AppendMode"/>.</remarks>
        public object? AppendMode = null;

        /// <summary>
        /// List of locations at which to place babbling brook sounds.
        /// </summary>
        public List<Location>? BabblingBrookSounds = null;

        /// <summary>
        /// List of locations at which to place big waterfall sounds.
        /// </summary>
        public List<Location>? BigWaterfallSounds = null;

        /// <summary>
        /// List of locations at which to place crackling fire sounds.
        /// </summary>
        public List<Location>? CracklingFireSounds = null;

        /// <summary>
        /// List of locations at which to place cricket sounds.
        /// </summary>
        public List<Location>? CricketSounds = null;

        /// <summary>
        /// List of locations at which to place engine sounds.
        /// </summary>
        public List<Location>? EngineSounds = null;

        /// <summary>
        /// List of locations at which to place waterfall sounds.
        /// </summary>
        public List<Location>? WaterfallSounds = null;
    }
}
