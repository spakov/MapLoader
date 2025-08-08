using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MBasics
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JBasics.Basics"/>
    /// </summary>
    internal class Basics : Model
    {
        /// <summary>
        /// Initializes a <see cref="Basics"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="basics">The <see
        /// cref="JModels.JMap.JOutdoors.JBasics.Basics"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Basics(ModelTree modelTree, JModels.JMap.JOutdoors.JBasics.Basics? basics, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "Buildable",
                basics?.Buildable,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.buildable"
                }
            );

            AddField<int>(
                "DigClayChance",
                basics?.DigClayChance,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 5,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.dig-clay-chance"
                }
            );

            AddField<int>(
                "DirtDecayChance",
                basics?.DirtDecayChance,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 10,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.dirt-decay-chance"
                }
            );

            AddField<bool>(
                "GiantCrops",
                basics?.GiantCrops,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.giant-crops"
                }
            );

            AddField<bool>(
                "GreenRainSpawns",
                basics?.GreenRainSpawns,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.green-rain-spawns"
                }
            );

            AddField<bool>(
                "Plantable",
                basics?.Plantable,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.plantable"
                }
            );
        }
    }
}
