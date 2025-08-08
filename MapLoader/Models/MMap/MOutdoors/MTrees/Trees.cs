using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MTrees
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JTrees.Trees"/>
    /// </summary>
    internal class Trees : Model
    {
        /// <summary>
        /// Initializes a <see cref="Trees"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="trees">The <see
        /// cref="JModels.JMap.JOutdoors.JTrees.Trees"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Trees(ModelTree modelTree, JModels.JMap.JOutdoors.JTrees.Trees? trees, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                trees?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "OakTrees",
                trees?.OakTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.oak-trees"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "MapleTrees",
                trees?.MapleTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.maple-trees"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "PineTrees",
                trees?.PineTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.pine-trees"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "PalmTrees",
                trees?.PalmTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.palm-trees"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "MushroomTrees",
                trees?.MushroomTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.mushroom-trees"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "MahoganyTrees",
                trees?.MahoganyTrees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.mahogany-trees"
                }
            );
        }
    }
}
