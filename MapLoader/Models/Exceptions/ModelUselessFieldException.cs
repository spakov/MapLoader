using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents the existence of a Field that does nothing, due to the
    /// existence of another Field or Model.
    /// </summary>
    internal class ModelUselessFieldException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelUselessFieldException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// <param name="aPath">The <see cref="DataHelper.Data"/> path of the
        /// Field.</param>
        /// <param name="bPath">The <see cref="DataHelper.Data"/> path of the
        /// second Field or Model.</param>
        public ModelUselessFieldException(Criticality criticality, string aPath, string bPath) : base(criticality, I18n.Error_Model_UselessField(aPath, bPath))
        {
        }
    }
}
