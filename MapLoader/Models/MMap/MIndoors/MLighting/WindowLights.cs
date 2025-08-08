using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MMap.MIndoors.MLighting
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JIndoors.JLighting.WindowLights"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JOutdoors.Outdoors"/>
    internal class WindowLights : Model
    {
        /// <summary>
        /// Initializes an <see cref="WindowLights"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="windowLights">The <see
        /// cref="JModels.JMap.JIndoors.JLighting.WindowLights"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public WindowLights(ModelTree modelTree, JModels.JMap.JIndoors.JLighting.WindowLights? windowLights, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                windowLights?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JMap.JIndoors.JLighting.WindowLightTile, WindowLightTile>(
                "WindowLightTiles",
                windowLights?.WindowLightTiles,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.window-light-tiles"
                }
            );
        }
    }
}
