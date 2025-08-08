using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors.JArtifactSpots
{
    /// <summary>
    /// Represents map artifact spots settings.
    /// </summary>
    internal class ArtifactSpots : JModel
    {
        /// <summary>
        /// List of artifacts.
        /// </summary>
        public List<Artifact>? Artifacts = null;
    }
}
