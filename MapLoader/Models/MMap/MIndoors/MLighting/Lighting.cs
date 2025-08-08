using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MIndoors.MLighting
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JIndoors.JLighting.Lighting"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JOutdoors.Outdoors"/>
    internal class Lighting : Model
    {
        /// <summary>
        /// Initializes a <see cref="Lighting"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="lighting">The <see
        /// cref="JModels.JMap.JIndoors.JLighting.Lighting"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Lighting(ModelTree modelTree, JModels.JMap.JIndoors.JLighting.Lighting? lighting, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "IgnoreLightingTiles",
                lighting?.IgnoreLightingTiles,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.ignore-lighting-tiles"
                }
            );

            AddModel<JModels.JMap.JIndoors.JLighting.AmbientLighting, AmbientLighting>(
                "AmbientLighting",
                lighting?.AmbientLighting,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.ambient-lighting"
                }
            );

            AddModel<JModels.JMap.JIndoors.JLighting.WindowLights, WindowLights>(
                "WindowLights",
                lighting?.WindowLights,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.window-lights"
                }
            );
        }
    }
}
