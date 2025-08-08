using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.Fish"/>
    /// </summary>
    internal class Fish : Model
    {
        /// <summary>
        /// Initializes a <see cref="Fish"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="fish">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.Fish"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Fish(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.Fish? fish, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "GameItem",
                fish?.GameItem,
                new()
                {
                    IsRequired = true,
                    ItemType = Fields.ItemType.Object,
                    DocKey = "fish.game-item"
                }
            );

            AddField<int>(
                "Count",
                fish?.Count,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 1,
                    MinimumValue = 1,
                    MaximumValue = 9,
                    DocKey = "fish.count"
                }
            );
        }
    }
}
