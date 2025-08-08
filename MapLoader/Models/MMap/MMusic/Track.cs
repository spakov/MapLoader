using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MMusic
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JMusic.Track"/>
    /// </summary>
    internal class Track : Model
    {
        /// <summary>
        /// Initializes a <see cref="Track"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="track">The <see
        /// cref="JModels.JMap.JMusic.Track"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Track(ModelTree modelTree, JModels.JMap.JMusic.Track? track, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "AudioCue",
                track?.AudioCue,
                new()
                {
                    IsRequired = true,
                    IsAudioCue = true,
                    DocKey = $"{schema.DocKey}.audio-cue"
                }
            );
        }
    }
}
