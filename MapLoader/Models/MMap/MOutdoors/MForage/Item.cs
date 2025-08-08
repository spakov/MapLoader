using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MForage
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JForage.Item"/>
    /// </summary>
    internal class Item : Model
    {
        /// <summary>
        /// Initializes an <see cref="Item"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="item">The <see
        /// cref="JModels.JMap.JOutdoors.JForage.Item"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Item(ModelTree modelTree, JModels.JMap.JOutdoors.JForage.Item? item, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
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
                    DefaultValue = 100,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.chance"
                }
            );

            AddModel<JModels.JCommon.Seasons, Seasons>(
                "During",
                item?.During,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.during"
                }
            );
        }
    }
}
