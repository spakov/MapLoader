using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MGroundItems
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JGroundItems.GroundItem"/>
    /// </summary>
    internal class GroundItem : Model
    {
        /// <summary>
        /// Initializes a <see cref="GroundItem"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="groundItem">The <see
        /// cref="JModels.JMap.JGroundItems.GroundItem"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public GroundItem(ModelTree modelTree, JModels.JMap.JGroundItems.GroundItem? groundItem, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "MaximumOnGround",
                groundItem?.MaximumOnGround,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 3,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.maximum-on-ground"
                }
            );

            AddModel<JModels.JCommon.Rectangle, Rectangle>(
                "Area",
                groundItem?.Area,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.area"
                }
            );

            AddList<JModels.JMap.JGroundItems.ItemSet, ItemSet>(
                "ItemSets",
                groundItem?.ItemSets,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.item-sets"
                }
            );
        }
    }
}
