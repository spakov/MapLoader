using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MForage
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JForage.Forage"/>
    /// </summary>
    internal class Forage : Model
    {
        /// <summary>
        /// Initializes a <see cref="Forage"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="forage">The <see
        /// cref="JModels.JMap.JOutdoors.JForage.Forage"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Forage(ModelTree modelTree, JModels.JMap.JOutdoors.JForage.Forage? forage, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "MinimumPerDay",
                forage?.MinimumPerDay,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    DocKey = $"{schema.DocKey}.minimum-per-day"
                }
            );

            AddField<int>(
                "MaximumPerDay",
                forage?.MaximumPerDay,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 4,
                    DocKey = $"{schema.DocKey}.maximum-per-day"
                }
            );

            AddField<int>(
                "MaximumOnGround",
                forage?.MaximumOnGround,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    DocKey = $"{schema.DocKey}.maximum-on-ground"
                }
            );

            AddList<JModels.JMap.JOutdoors.JForage.Item, Item>(
                "Items",
                forage?.Items,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.items"
                }
            );
        }
    }
}
