using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MDailyStumps
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JOutdoors.JDailyStumps.DailyStumps"/>
    /// </summary>
    internal class DailyStumps : Model
    {
        /// <summary>
        /// Initializes a <see cref="DailyStumps"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="dailyStumps">The <see
        /// cref="JModels.JMap.JOutdoors.JDailyStumps.DailyStumps"/> used
        /// to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public DailyStumps(ModelTree modelTree, JModels.JMap.JOutdoors.JDailyStumps.DailyStumps? dailyStumps, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                dailyStumps?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "At",
                dailyStumps?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.at"
                }
            );
        }
    }
}
