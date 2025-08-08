using MapLoader.DataHelper;
using MapLoader.Exceptions;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Represents an asset file not existing.
    /// </summary>
    internal class ModelAssetNotFoundException : ModelException
    {
        /// <summary>
        /// Initializes a <see cref="ModelAssetNotFoundException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc/></param>
        /// /// <param name="requiredBy">The <see cref="Data"/> path that requires this
        /// asset.</param>
        /// <param name="filename">The name of the asset file that must
        /// exist.</param>
        public ModelAssetNotFoundException(Criticality criticality, string requiredBy, string filename) : base(criticality, I18n.Error_Model_AssetNotFound(requiredBy, filename))
        {
        }
    }
}
