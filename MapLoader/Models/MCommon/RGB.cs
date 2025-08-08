using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MCommon
{
    /// <summary>
    /// <inheritdoc cref="JModels.JCommon.RGB"/>
    /// </summary>
    internal class RGB : Model
    {
        /// <summary>
        /// Initializes an <see cref="RGB"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="rgb">The <see
        /// cref="JModels.JCommon.RGB"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public RGB(ModelTree modelTree, JModels.JCommon.RGB? rgb, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "Red",
                rgb?.Red,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 0,
                    MaximumValue = 255,
                    DocKey = "rgb.red"
                }
            );

            AddField<int>(
                "Green",
                rgb?.Green,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 0,
                    MaximumValue = 255,
                    DocKey = "rgb.green"
                }
            );

            AddField<int>(
                "Blue",
                rgb?.Blue,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 0,
                    MaximumValue = 255,
                    DocKey = "rgb.blue"
                }
            );
        }
    }
}
