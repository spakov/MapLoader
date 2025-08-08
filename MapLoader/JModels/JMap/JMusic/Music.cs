using MapLoader.JModels;
using MapLoader.JModels.JCommon;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JMusic
{
    /// <summary>
    /// Represents music, corresponding to the music-related location
    /// properties.
    /// </summary>
    internal class Music : JModel
    {
        /// <summary>
        /// Music tracks to play.
        /// </summary>
        /// <remarks>Corresponds to <c>Music</c>.</remarks>
        public List<Track>? Playlist = null;

        /// <summary>
        /// The seasons during which to fall back to default game music.
        /// </summary>
        /// <remarks>Corresponds to <c>MusicIgnoredInSpring</c>,
        /// <c>MusicIgnoredInSummer</c>, <c>MusicIgnoredInFall</c>, and
        /// <c>MusicIgnoredInWinter</c>.</remarks>
        public Seasons? IgnoreDuring = null;

        /// <summary>
        /// Whether to fall back to default game music on windy fall days.
        /// </summary>
        /// <remarks>Corresponds to <c>MusicIgnoredInFallDebris</c>.</remarks>
        public object? IgnoreOnWindyFallDays = null;

        /// <summary>
        /// Whether to fall back to default game music while it's raining.
        /// </summary>
        /// <remarks>Corresponds to <c>MusicIgnoredInRain</c>.</remarks>
        public object? IgnoreWhileRaining = null;
    }
}
