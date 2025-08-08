using MapLoader.DataHelper;
using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents an attempt to add too many animals to a building.
    /// </summary>
    internal class ModelTooManyAnimalsException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelAssetNotFoundException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// <param name="animal">A description of the Animal that cannot be added
        /// to the Building.</param>
        /// <param name="buildingPath">The <see cref="Data"/> path of the Building
        /// that has too many Animals.</param>
        /// <param name="capacity">The maximum number of Animals allowed in this
        /// Building.</param>
        public ModelTooManyAnimalsException(Criticality criticality, string animal, string buildingPath, int capacity) : base(criticality, I18n.Error_Model_TooManyAnimals(animal, buildingPath, capacity))
        {
        }
    }
}
