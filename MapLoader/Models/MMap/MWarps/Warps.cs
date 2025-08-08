using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MMap.MWarps
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JWarps.Warps"/>
    /// </summary>
    internal class Warps : Model
    {
        /// <summary>
        /// Initializes a <see cref="Warps"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="warpSettings">The <see
        /// cref="JModels.JMap.JWarps.Warps"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Warps(ModelTree modelTree, JModels.JMap.JWarps.Warps? warpSettings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                warpSettings?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JMap.JWarps.WarpLocation, WarpLocation>(
                "WarpLocations",
                warpSettings?.WarpLocations,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.warp-locations"
                }
            );
        }
    }
}
