using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents attempting to deserialize a JSON file that does not exist.
    /// </summary>
    internal class ModelFileNotFoundException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelFileNotFoundException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// <param name="filename">The name of the file that was being
        /// deserialized.</param>
        public ModelFileNotFoundException(Criticality criticality, string filename) : base(criticality, I18n.Error_Model_FileNotFound(filename))
        {
        }
    }
}
