using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MOutdoorSounds
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JOutdoors.JOutdoorSounds.OutdoorSounds"/>
    /// </summary>
    internal class OutdoorSounds : Model
    {
        /// <summary>
        /// Initializes an <see cref="OutdoorSounds"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="ambientSounds">The <see
        /// cref="JModels.JMap.JOutdoors.JOutdoorSounds.OutdoorSounds"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public OutdoorSounds(ModelTree modelTree, JModels.JMap.JOutdoors.JOutdoorSounds.OutdoorSounds? ambientSounds, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                ambientSounds?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "BabblingBrookSounds",
                ambientSounds?.BabblingBrookSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.babbling-brook-sounds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "BigWaterfallSounds",
                ambientSounds?.BigWaterfallSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.big-waterfall-sounds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "CracklingFireSounds",
                ambientSounds?.CracklingFireSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.crackling-fire-sounds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "CricketSounds",
                ambientSounds?.CricketSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.cricket-sounds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "EngineSounds",
                ambientSounds?.EngineSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.engine-sounds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "WaterfallSounds",
                ambientSounds?.WaterfallSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.waterfall-sounds"
                }
            );
        }
    }
}
