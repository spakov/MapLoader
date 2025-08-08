using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MFarmhouse.MGift
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarmhouse.JGift.Gift"/>
    /// </summary>
    internal class Gift : Model
    {
        /// <summary>
        /// Initializes a <see cref="Gift"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="gift">The <see
        /// cref="JModels.JFarmhouse.JGift.Gift"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Gift(ModelTree modelTree, JModels.JFarmhouse.JGift.Gift? gift, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "At",
                gift?.At,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.at"
                }
            );

            AddField<AppendMode>(
                "AppendMode",
                gift?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JFarmhouse.JGift.Item, Item>(
                "Items",
                gift?.Items,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.items"
                }
            );
        }
    }
}
