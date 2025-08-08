using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.AnimalBuilding"/>
    /// </summary>
    internal abstract class AnimalBuilding : Building
    {
        protected int capacity;
        protected List<string> animalTypes;

        /// <summary>
        /// Initializes an <see cref="AnimalBuilding"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="animalBuilding">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.AnimalBuilding"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public AnimalBuilding(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.AnimalBuilding? animalBuilding, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, animalBuilding, schema, criticality, postInitValidator)
        {
            capacity = 0;
            animalTypes = new();
        }

        /// <summary>
        /// Validates animal counts for an AnimalBuilding.
        /// </summary>
        /// <param name="data"><inheritdoc cref="ModelManager.Data"
        /// path="/summary"/></param>
        /// <param name="path">The Model's <see cref="Data"/> path.</param>
        /// <param name="capacity">The capacity of the Barn.</param>
        /// <param name="animals">The animals that could be contained in the
        /// Barn.</param>
        /// <exception cref="ModelTooManyAnimalsException"></exception>
        protected void AnimalCountValidator(Data data, string path, int capacity, List<string> animals)
        {
            List<string> animalBuildingPathParts = path.Split(Data.PathSeparator).ToList();

            // Get modelTree list
            animalBuildingPathParts.RemoveAt(animalBuildingPathParts.Count - 1);

            // Get list's Model
            animalBuildingPathParts.RemoveAt(animalBuildingPathParts.Count - 1);

            int animalCount = 0;

            foreach (string animal in animals)
            {
                data.IfHas(string.Join(Data.PathSeparator, animalBuildingPathParts), animalBuilding =>
                {
                    animalCount += animalBuilding.Children(animal).Count;

                    if (animalCount > capacity)
                    {
                        throw new ModelTooManyAnimalsException(
                            criticality,
                            animal: data.Has($"{path}.Name")
                                ? data.As<string>($"{path}.Name")
                                : path,
                            animalBuilding.Path,
                            capacity
                        );
                    }
                });
            }
        }

        /// <summary>
        /// Animal count validator <see cref="Action{T1, T2}"/> useable as a
        /// <see cref="Model.PostInitValidator"/>.
        /// </summary>
        /// <param name="data"><inheritdoc
        /// cref="AnimalCountValidator(Data, string, int, List{string})"
        /// path="/param[@name='data']"/></param>
        /// <param name="path"><inheritdoc
        /// cref="AnimalCountValidator(Data, string, int, List{string})"
        /// path="/param[@name='path']"/></param>
        protected void AnimalCountValidator(Data data, string path)
        {
            AnimalCountValidator(
                data,
                path,
                capacity,
                animalTypes
            );
        }
    }
}
