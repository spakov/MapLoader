using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MWarps
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JWarps"/>
    /// </summary>
    internal class WarpLocation : Model
    {
        /// <summary>
        /// Initializes a <see cref="WarpLocation"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="warpLocation">The <see
        /// cref="JModels.JMap.JWarps.WarpLocation"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public WarpLocation(ModelTree modelTree, JModels.JMap.JWarps.WarpLocation? warpLocation, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "To",
                warpLocation?.To,
                new()
                {
                    IsRequired = true,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.MapProperty,
                    DocKey = $"{schema.DocKey}.to"
                }
            );

            AddList<JModels.JMap.JWarps.WarpPair, WarpPair>(
                "WarpPairs",
                warpLocation?.WarpPairs,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.warp-pairs"
                }
            );
        }
    }
}
