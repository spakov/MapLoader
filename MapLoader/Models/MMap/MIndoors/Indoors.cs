using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MMap.MIndoors.MLighting;
using System;

namespace MapLoader.Models.MMap.MIndoors
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JIndoors.Indoors"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JOutdoors.Outdoors"/>
    internal class Indoors : Model
    {
        /// <summary>
        /// Initializes an <see cref="Indoors"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="indoors">The <see
        /// cref="JModels.JMap.JIndoors.Indoors"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Indoors(ModelTree modelTree, JModels.JMap.JIndoors.Indoors? indoors, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "IsGreenhouse",
                indoors?.IsGreenhouse,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.is-greenhouse"
                }
            );

            AddField<bool>(
                "TreatAsOutdoors",
                indoors?.TreatAsOutdoors,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.treat-as-outdoors"
                }
            );

            AddField<bool>(
                "WaterLogic",
                indoors?.WaterLogic,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.water-logic"
                }
            );

            AddModel<JModels.JMap.JIndoors.JLighting.Lighting, Lighting>(
                "Lighting",
                indoors?.Lighting,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.lighting"
                }
            );
        }
    }
}
