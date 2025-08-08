using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents attempting to add too many items to a list.
    /// </summary>
    internal class ModelListOutOfBoundsException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelListOutOfBoundsException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// <param name="maxListItem">The maximum list item index.</param>
        public ModelListOutOfBoundsException(Criticality criticality, int maxListItem) : base(criticality, I18n.Error_Model_ListOutOfBounds(maxListItem))
        {
        }
    }
}
