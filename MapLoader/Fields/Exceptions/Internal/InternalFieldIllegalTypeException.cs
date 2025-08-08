using MapLoader.Exceptions;

namespace MapLoader.Fields.Exceptions.Internal
{
    /// <summary>
    /// Represents an illegal value type of a <see cref="Field"/> object.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalFieldIllegalTypeException : InternalFieldException
    {
        /// <summary>
        /// Initializes an <see cref="InternalFieldIllegalTypeException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="type">The type that caused this exception.</param>
        public InternalFieldIllegalTypeException(Criticality criticality, string type) : base(criticality, I18n.Error_Internal_IllegalType(type))
        {
        }
    }
}
