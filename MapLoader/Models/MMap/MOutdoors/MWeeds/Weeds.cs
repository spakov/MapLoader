using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MWeeds
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JWeeds.Weeds"/>
    /// </summary>
    internal class Weeds : Model
    {
        /// <summary>
        /// Initializes a <see cref="Weeds"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="weeds">The <see
        /// cref="JModels.JMap.JOutdoors.JWeeds.Weeds"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Weeds(ModelTree modelTree, JModels.JMap.JOutdoors.JWeeds.Weeds? weeds, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "Disable",
                weeds?.Disable,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.disable"
                }
            );

            AddField<int>(
                "MinimumPerDay",
                weeds?.MinimumPerDay,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.minimum-per-day"
                }
            );

            AddField<int>(
                "MaximumPerDay",
                weeds?.MaximumPerDay,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 5,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.maximum-per-day"
                }
            );

            AddField<int>(
                "NewYearMultiplier",
                weeds?.NewYearMultiplier,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 15,
                    MinimumValue = 1,
                    DocKey = $"{schema.DocKey}.new-year-multiplier"
                }
            );
        }
    }
}
