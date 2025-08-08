using MapLoader.Exceptions;

namespace MapLoader.SMAPI.ContentPacks.Exceptions
{
    /// <summary>
    /// Represents the failure of a <see cref="ContentPack"/>.
    /// </summary>
    /// <remarks><inheritdoc cref="InternalException" path="/remarks"/></remarks>
    class InternalContentPackFailedException : InternalException
    {
        /// <summary>
        /// Initializes an <see cref="InternalContentPackFailedException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalException.InternalException"
        /// path="/param[@name='criticality']"/></param>
        public InternalContentPackFailedException(Criticality criticality) : base(criticality, message: null)
        {
        }
    }
}
