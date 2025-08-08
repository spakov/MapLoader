using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MGroundItems
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JGroundItems.ItemSet"/>
    /// </summary>
    internal class ItemSet : Model
    {
        /// <summary>
        /// Initializes an <see cref="ItemSet"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="itemSet">The <see
        /// cref="JModels.JMap.JGroundItems.ItemSet"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public ItemSet(ModelTree modelTree, JModels.JMap.JGroundItems.ItemSet? itemSet, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "MaximumPerDay",
                itemSet?.MaximumPerDay,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 3,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.maximum-per-day"
                }
            );

            AddModel<JModels.JCommon.Seasons, Seasons>(
                "During",
                itemSet?.During,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.during"
                }
            );

            AddList<JModels.JMap.JGroundItems.Item, Item>(
                "Items",
                itemSet?.Items,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.items"
                }
            );
        }
    }
}
