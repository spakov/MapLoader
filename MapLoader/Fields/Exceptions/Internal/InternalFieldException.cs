using MapLoader.Exceptions;

namespace MapLoader.Fields.Exceptions.Internal
{
    /// <summary>
    /// Base class for exceptions thrown when a problem occurs in a
    /// <see cref="Field"/> object that is likely from a programming error.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalFieldException : InternalException
    {
        /// <summary>
        /// Initializes an <see cref="InternalFieldException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalException.InternalException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="message"><inheritdoc
        /// cref="InternalException.InternalException"
        /// path="/param[@name='message']"/></param>
        public InternalFieldException(Criticality criticality, string? message) : base(criticality, $"{I18n.Error_Internal_Error()}: {(message is null ? I18n.Error_Internal_Unspecified() : message)} {I18n.Error_Internal_PleaseReport()}")
        {
        }
    }
}
