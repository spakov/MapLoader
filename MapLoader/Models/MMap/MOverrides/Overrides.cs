using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MMap.MOverrides
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOverrides.Overrides"/>
    /// </summary>
    internal class Overrides : Model
    {
        /// <summary>
        /// Initializes an <see cref="Overrides"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="overrides">The <see
        /// cref="JModels.JMap.JOverrides.Overrides"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Overrides(ModelTree modelTree, JModels.JMap.JOverrides.Overrides? overrides, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<Season>(
                "AlwaysSeason",
                overrides?.AlwaysSeason,
                new()
                {
                    IsRequired = false,
                    ValidChoices = typeof(Season),
                    DefaultValue = new NullDefaultValue(),
                    DocKey = $"{schema.DocKey}.always-season"
                }
            );

            AddField<bool>(
                "ForageEverywhere",
                overrides?.ForageEverywhere,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.forage-everywhere"
                }
            );

            AddField<bool>(
                "TreesPlantableEverywhere",
                overrides?.TreesPlantableEverywhere,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.trees-plantable-everywhere"
                }
            );
        }
    }
}
