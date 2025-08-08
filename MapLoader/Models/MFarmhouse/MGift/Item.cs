using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarmhouse.MGift
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarmhouse.JGift.Item"/>
    /// </summary>
    internal class Item : Model
    {
        /// <summary>
        /// Initializes an <see cref="Item"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="item">The <see
        /// cref="JModels.JFarmhouse.JGift.Item"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Item(ModelTree modelTree, JModels.JFarmhouse.JGift.Item? item, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "GameItem",
                item?.GameItem,
                new()
                {
                    IsRequired = true,
                    ItemType = Fields.ItemType.Qualified,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.MapProperty,
                    DocKey = $"{schema.DocKey}.game-item"
                }
            );

            AddField<int>(
                "Count",
                item?.Count,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 1,
                    DocKey = $"{schema.DocKey}.count"
                }
            );
        }
    }
}
