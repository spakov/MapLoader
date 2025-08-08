using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JMusic
{
    /// <summary>
    /// Represents a music track, corresponding to an entry in the <c>Music</c>
    /// location property.
    /// </summary>
    internal class Track : JModel
    {
        /// <summary>
        /// The audio cue to play.
        /// </summary>
        public object? AudioCue = null;
    }
}
