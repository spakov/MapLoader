using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.FishPond"/>
    /// </summary>
    internal class FishPond : Building
    {
        /// <summary>
        /// Initializes a <see cref="FishPond"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="pond">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.FishPond"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public FishPond(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.FishPond? pond, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, pond, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JFarm.JPlaceBuildings.Fish, Fish>(
                "Fish",
                pond?.Fish,
                new()
                {
                    IsRequired = false,
                    DocKey = "fish"
                }
            );
        }
    }
}
