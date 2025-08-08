using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MForage
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JFarm.JForage.Forage"/>
    /// </summary>
    internal class Forage : Model
    {
        /// <summary>
        /// Initializes a <see cref="Forage"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="forage">The <see
        /// cref="JModels.JFarm.JGame.Game"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Forage(ModelTree modelTree, JModels.JFarm.JForage.Forage? forage, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "BeachForage",
                forage?.BeachForage,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.beach-forage"
                }
            );

            AddField<bool>(
                "ForestForage",
                forage?.ForestForage,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.forest-forage"
                }
            );
        }
    }
}
