using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MMusic
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JMusic.Music"/>
    /// </summary>
    internal class Music : Model
    {
        /// <summary>
        /// Initializes a <see cref="Music"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="music">The <see
        /// cref="JModels.JMap.JMusic.Music"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Music(ModelTree modelTree, JModels.JMap.JMusic.Music? music, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddList<JModels.JMap.JMusic.Track, Track>(
                "Playlist",
                music?.Playlist,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.playlist"
                }
            );

            AddModel<JModels.JCommon.Seasons, Seasons>(
                "IgnoreDuring",
                music?.IgnoreDuring,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.ignore-during"
                }
            );

            AddField<bool>(
                "IgnoreOnWindyFallDays",
                music?.IgnoreOnWindyFallDays,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.ignore-on-windy-fall-days"
                }
            );

            AddField<bool>(
                "IgnoreWhileRaining",
                music?.IgnoreWhileRaining,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.ignore-while-raining"
                }
            );
        }
    }
}
