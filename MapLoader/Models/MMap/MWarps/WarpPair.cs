using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MWarps
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JWarps.WarpPair"/>
    /// </summary>
    internal class WarpPair : Model
    {
        /// <summary>
        /// Initializes a <see cref="WarpPair"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="warp">The <see
        /// cref="JModels.JMap.JWarps.WarpPair"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public WarpPair(ModelTree modelTree, JModels.JMap.JWarps.WarpPair? warp, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "From",
                warp?.From,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.from"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "To",
                warp?.To,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.to"
                }
            );
        }
    }
}
