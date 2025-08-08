using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MGrass
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JGrass.Grass"/>
    /// </summary>
    internal class Grass : Model
    {
        /// <summary>
        /// Initializes a <see cref="Grass"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="grass">The <see
        /// cref="JModels.JMap.JOutdoors.JGrass.Grass"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Grass(ModelTree modelTree, JModels.JMap.JOutdoors.JGrass.Grass? grass, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "Spread",
                grass?.Spread,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.spread"
                }
            );

            AddField<bool>(
                "SpreadInWinter",
                grass?.SpreadInWinter,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.spread-in-winter"
                }
            );

            AddField<bool>(
                "SurviveInWinter",
                grass?.SpreadInWinter,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.survive-in-winter"
                }
            );

            AddField<NewYearSpawnMode>(
                "NewYearSpawnMode",
                grass?.NewYearSpawnMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(NewYearSpawnMode),
                    DocKey = $"{schema.DocKey}.new-year-spawn"
                }
            );
        }
    }
}
