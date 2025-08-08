using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MLogic
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JLogic.Logic"/>
    /// </summary>
    internal class Logic : Model
    {
        /// <summary>
        /// Initializes an <see cref="Logic"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="logic">The <see
        /// cref="JModels.JMap.JLogic.Logic"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Logic(ModelTree modelTree, JModels.JMap.JLogic.Logic? logic, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "Caskable",
                logic?.Caskable,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.caskable"
                }
            );

            AddField<bool>(
                "KeepPlayerCentered",
                logic?.KeepPlayerCentered,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.keep-player-centered"
                }
            );

            AddField<bool>(
                "PassOutSafe",
                logic?.PassOutSafe,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.pass-out-safe"
                }
            );

            AddModel<JModels.JCommon.Rectangle, Rectangle>(
                "ScreenshotRegion",
                logic?.ScreenshotRegion,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.screenshot-region"
                }
            );

            AddModel<JModels.JCommon.Rectangle, Rectangle>(
                "ViewportClamp",
                logic?.ViewportClamp,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.viewport-clamp"
                }
            );
        }
    }
}
