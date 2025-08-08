using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MCommon
{
    /// <summary>
    /// <inheritdoc cref="JModels.JCommon.Range"/>
    /// </summary>
    internal class Range : Model
    {
        /// <summary>
        /// Initializes a <see cref="Range"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="range">The <see
        /// cref="JModels.JCommon.Range"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Range(ModelTree modelTree, JModels.JCommon.Range? range, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "Minimum",
                range?.Minimum,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    DocKey = "range.minimum"
                }
            );

            AddField<int>(
                "Maximum",
                range?.Maximum,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    DocKey = "range.maximum"
                }
            );
        }
    }
}
