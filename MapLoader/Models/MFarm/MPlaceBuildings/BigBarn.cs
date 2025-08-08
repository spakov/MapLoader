using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.BigBarn"/>
    /// </summary>
    internal class BigBarn : Barn
    {
        /// <summary>
        /// Initializes a <see cref="BigBarn"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="bigBarn">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.BigBarn"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public BigBarn(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.BigBarn? bigBarn, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, bigBarn, schema, criticality, postInitValidator)
        {
            capacity = 8;
            animalTypes.Add("Goats");

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Goats",
                bigBarn?.Goats,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.goats"
                },
                AnimalCountValidator
            );
        }
    }
}
