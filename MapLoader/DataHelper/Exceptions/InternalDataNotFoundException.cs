using MapLoader.Exceptions;

namespace MapLoader.DataHelper.Exceptions
{
    /// <summary>
    /// Represents a bad path within a <see cref="Data"/> object.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalDataNotFoundException : InternalDataException
    {
        /// <summary>
        /// Initializes an <see cref="InternalDataNotFoundException"/>.
        /// </summary>
        /// <remarks>Represents the case in which the path was not
        /// canonicalized.</remarks>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataException.InternalDataException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="path">The path that was requested.</param>
        public InternalDataNotFoundException(Criticality criticality, string path) : base(criticality, I18n.Error_Internal_DataNotFound(path))
        {
        }

        /// <summary>
        /// <inheritdoc cref="InternalDataNotFoundException(Criticality, string)"
        /// path="/summary"/>
        /// </summary>
        /// <remarks>Represents the case in which the path was
        /// canonicalized.</remarks>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataNotFoundException(Criticality, string)"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="path"><inheritdoc
        /// cref="InternalDataNotFoundException(Criticality, string)"
        /// path="/param[@name='path']"/></param>
        /// <param name="canonicalPath">The canonicalized version of the path
        /// that was requested.</param>
        public InternalDataNotFoundException(Criticality criticality, string path, string canonicalPath) : base(criticality, I18n.Error_Internal_DataNotFound_Canonical(path, canonicalPath))
        {
        }
    }
}
