using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.DeluxeBarn"/>
    /// </summary>
    internal class DeluxeBarn : BigBarn
    {
        /// <summary>
        /// Initializes a <see cref="DeluxeBarn"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="deluxeBarn">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.DeluxeBarn"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public DeluxeBarn(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.DeluxeBarn? deluxeBarn, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, deluxeBarn, schema, criticality, postInitValidator)
        {
            capacity = 12;
            animalTypes.AddRange(new List<string>() { "Pigs", "Sheep" });

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Pigs",
                deluxeBarn?.Pigs,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.pigs"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Animal, Animal>(
                "Sheep",
                deluxeBarn?.Sheep,
                new()
                {
                    IsRequired = false,
                    DocKey = "animal.sheep"
                },
                AnimalCountValidator
            );
        }
    }
}
