using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.DeluxeCoop"/>
    /// </summary>
    internal class DeluxeCoop : BigCoop
    {
        /// <summary>
        /// Initializes a <see cref="DeluxeCoop"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="deluxeCoop">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.DeluxeCoop"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public DeluxeCoop(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.DeluxeCoop? deluxeCoop, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, deluxeCoop, schema, criticality, postInitValidator)
        {
            capacity = 12;
            animalTypes.Add("Rabbits");

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Rabbits",
                deluxeCoop?.Rabbits,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.rabbits"
                },
                AnimalCountValidator
            );
        }
    }
}
