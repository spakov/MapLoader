using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents the existence of a Model that cannot coexist with another
    /// Model.
    /// </summary>
    internal class ModelMutexException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelMutexException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// <param name="modelPath">The <see cref="DataHelper.Data"/> path of the
        /// Model that caused this error.</param>
        /// <param name="modelPaths">The <see cref="DataHelper.Data"/> paths of
        /// other Models with the same key.</param>
        public ModelMutexException(Criticality criticality, string modelPath, string modelPaths) : base(criticality, I18n.Error_Model_Mutex(modelPath, modelPaths))
        {
        }
    }
}
