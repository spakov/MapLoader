using MapLoader.Exceptions;

namespace MapLoader.DataHelper.Exceptions
{
    /// <summary>
    /// Represents a path collision within a <see cref="Data"/> object.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalDataPathCollisionException : InternalDataException
    {
        /// <summary>
        /// Initializes an <see cref="InternalDataPathCollisionException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataException.InternalDataException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="path">The path at which the collision was
        /// detected.</param>
        public InternalDataPathCollisionException(Criticality criticality, string path) : base(criticality, I18n.Error_Internal_PathCollisionDetected(path))
        {
        }
    }
}
