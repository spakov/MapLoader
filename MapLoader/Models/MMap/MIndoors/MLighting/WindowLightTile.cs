using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MIndoors.MLighting
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JIndoors.JLighting.WindowLightTile"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JOutdoors.Outdoors"/>
    internal class WindowLightTile : Model
    {
        /// <summary>
        /// Initializes an <see cref="WindowLightTile"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="windowLightTile">The <see
        /// cref="JModels.JMap.JIndoors.JLighting.WindowLightTile"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public WindowLightTile(ModelTree modelTree, JModels.JMap.JIndoors.JLighting.WindowLightTile? windowLightTile, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "At",
                windowLightTile?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.at"
                }
            );

            AddField<LightType>(
                "LightType",
                windowLightTile?.LightType,
                new()
                {
                    IsRequired = false,
                    ValidChoices = typeof(LightType),
                    DefaultValue = LightType.Window,
                    DocKey = $"{schema.DocKey}.light-type"
                }
            );
        }
    }
}
