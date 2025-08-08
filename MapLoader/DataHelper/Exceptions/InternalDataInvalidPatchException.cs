using MapLoader.Exceptions;

namespace MapLoader.DataHelper.Exceptions
{
    /// <summary>
    /// Represents attempting to mark a non-<see cref="Fields.Field"/> as
    /// patched.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalDataInvalidPatchException : InternalDataException
    {
        /// <summary>
        /// Initializes an <see cref="InternalDataInvalidPatchException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataException.InternalDataException"
        /// path="/param[@name='criticality']"/></param>
        public InternalDataInvalidPatchException(Criticality criticality) : base(criticality, I18n.Error_Internal_InvalidPatch())
        {
        }
    }
}
