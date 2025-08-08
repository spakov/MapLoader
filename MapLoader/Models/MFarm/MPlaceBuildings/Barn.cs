using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.Barn"/>
    /// </summary>
    internal class Barn : AnimalBuilding
    {
        /// <summary>
        /// Initializes a <see cref="Barn"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="barn">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.Barn"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Barn(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.Barn? barn, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, barn, schema, criticality, postInitValidator)
        {
            capacity = 4;
            animalTypes.AddRange(new List<string>() { "BrownCows", "Ostriches", "WhiteCows" });

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "BrownCows",
                barn?.BrownCows,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.brown-cows"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Ostriches",
                barn?.Ostriches,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.ostriches"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "WhiteCows",
                barn?.WhiteCows,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.white-cows"
                },
                AnimalCountValidator
            );
        }
    }
}
