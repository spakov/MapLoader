using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MGroundItems
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JGroundItems.Item"/>
    /// </summary>
    internal class Item : Model
    {
        /// <summary>
        /// Initializes an <see cref="Item"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="item">The <see
        /// cref="JModels.JMap.JGroundItems.Item"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Item(ModelTree modelTree, JModels.JMap.JGroundItems.Item? item, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "GameItem",
                item?.GameItem,
                new()
                {
                    IsRequired = true,
                    ItemType = Fields.ItemType.Object,
                    DocKey = $"{schema.DocKey}.game-item"
                }
            );

            AddField<int>(
                "Chance",
                item?.Chance,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 25,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.chance"
                }
            );
        }
    }
}
