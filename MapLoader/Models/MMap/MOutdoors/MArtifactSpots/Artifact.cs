using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MArtifactSpots
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JArtifactSpots.Artifact"/>
    /// </summary>
    internal class Artifact : Model
    {
        /// <summary>
        /// Initializes an <see cref="Artifact"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="artifact">The <see
        /// cref="JModels.JMap.JOutdoors.JArtifactSpots.Artifact"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Artifact(ModelTree modelTree, JModels.JMap.JOutdoors.JArtifactSpots.Artifact? artifact, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "GameItem",
                artifact?.GameItem,
                new()
                {
                    IsRequired = true,
                    ItemType = Fields.ItemType.Object,
                    DocKey = $"{schema.DocKey}.game-item"
                }
            );

            AddField<int>(
                "Chance",
                artifact?.Chance,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 25,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.chance"
                }
            );

            AddModel<JModels.JCommon.Seasons, Seasons>(
                "During",
                artifact?.During,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.during"
                }
            );

            AddModel<JModels.JCommon.Range, MCommon.Range>(
                "StackSize",
                artifact?.StackSize,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.stack-size"
                }
            );
        }
    }
}
