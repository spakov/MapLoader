using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents attempting to deserialize a model that is required by the
    /// <see cref="Schema.IsRequired"/> property but does not exist in the JSON
    /// configuration.
    /// </summary>
    internal class ModelRequiredException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelRequiredException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        public ModelRequiredException(Criticality criticality) : base(criticality, I18n.Error_Model_Required())
        {
        }
    }
}
