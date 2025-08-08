using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.BigCoop"/>
    /// </summary>
    internal class BigCoop : Coop
    {
        /// <summary>
        /// Initializes a <see cref="BigCoop"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="bigCoop">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.BigCoop"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public BigCoop(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.BigCoop? bigCoop, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, bigCoop, schema, criticality, postInitValidator)
        {
            capacity = 8;
            animalTypes.AddRange(new List<string>() { "Dinosaurs", "Ducks", "GoldenChickens", "VoidChickens" });

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Dinosaurs",
                bigCoop?.Dinosaurs,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.dinosaurs"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Ducks",
                bigCoop?.Ducks,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.ducks"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "GoldenChickens",
                bigCoop?.GoldenChickens,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.golden-chickens"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "VoidChickens",
                bigCoop?.VoidChickens,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.void-chickens"
                },
                AnimalCountValidator
            );
        }
    }
}
