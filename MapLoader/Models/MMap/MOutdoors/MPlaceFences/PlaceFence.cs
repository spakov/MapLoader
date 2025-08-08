using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MPlaceFences
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JOutdoors.JPlaceFences.PlaceFence"/>
    /// </summary>
    internal class PlaceFence : Model
    {
        /// <summary>
        /// Initializes a <see cref="PlaceFence"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="placeFence">The <see
        /// cref="JModels.JMap.JOutdoors.JPlaceFences.PlaceFence"/> used
        /// to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public PlaceFence(ModelTree modelTree, JModels.JMap.JOutdoors.JPlaceFences.PlaceFence? placeFence, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<FenceType>(
                "Type",
                placeFence?.Type,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(FenceType),
                    DocKey = $"{schema.DocKey}.type"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "At",
                placeFence?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.at"
                }
            );
        }
    }
}
