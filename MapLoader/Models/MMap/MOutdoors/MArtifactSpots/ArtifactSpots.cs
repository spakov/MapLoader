using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MArtifactSpots
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JOutdoors.JArtifactSpots.ArtifactSpots"/>
    /// </summary>
    internal class ArtifactSpots : Model
    {
        /// <summary>
        /// Initializes an <see cref="ArtifactSpots"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="artifactSpots">The <see
        /// cref="JModels.JMap.JOutdoors.JArtifactSpots.ArtifactSpots"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public ArtifactSpots(ModelTree modelTree, JModels.JMap.JOutdoors.JArtifactSpots.ArtifactSpots? artifactSpots, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddList<JModels.JMap.JOutdoors.JArtifactSpots.Artifact, Artifact>(
                "Artifacts",
                artifactSpots?.Artifacts,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.artifacts"
                }
            );
        }
    }
}
