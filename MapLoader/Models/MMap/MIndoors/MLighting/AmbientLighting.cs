using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MIndoors.MLighting
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JIndoors.JLighting.AmbientLighting"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JOutdoors.Outdoors"/>
    internal class AmbientLighting : Model
    {
        /// <summary>
        /// Initializes an <see cref="AmbientLighting"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="ambientLighting">The <see
        /// cref="JModels.JMap.JIndoors.JLighting.AmbientLighting"/> used
        /// to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public AmbientLighting(ModelTree modelTree, JModels.JMap.JIndoors.JLighting.AmbientLighting? ambientLighting, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.RGB, RGB>(
                "Daytime",
                ambientLighting?.Daytime,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.daytime"
                }
            );

            AddModel<JModels.JCommon.RGB, RGB>(
                "Nighttime",
                ambientLighting?.Nighttime,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.nighttime"
                }
            );
        }
    }
}
