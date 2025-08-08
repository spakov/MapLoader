using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.Coop"/>
    /// </summary>
    internal class Coop : AnimalBuilding
    {
        /// <summary>
        /// Initializes a <see cref="Coop"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="coop">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.Coop"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Coop(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.Coop? coop, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, coop, schema, criticality, postInitValidator)
        {
            capacity = 4;
            animalTypes.AddRange(new List<string>() { "BlueChickens", "BrownChickens", "WhiteChickens" });

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "BlueChickens",
                coop?.BlueChickens,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.blue-chickens"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "BrownChickens",
                coop?.BrownChickens,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.brown-chickens"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "WhiteChickens",
                coop?.WhiteChickens,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.white-chickens"
                },
                AnimalCountValidator
            );
        }
    }
}
