using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.Animal"/>
    /// </summary>
    internal class Animal : Model
    {
        /// <summary>
        /// Initializes an <see cref="Animal"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="animal">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.Animal"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Animal(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.Animal? animal, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "Name",
                animal?.Name,
                new()
                {
                    IsRequired = true,
                    DocKey = "animal.name"
                }
            );
        }
    }
}
