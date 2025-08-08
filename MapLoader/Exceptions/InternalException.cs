using System;

namespace MapLoader.Exceptions
{
    /// <summary>
    /// Base class for exceptions thrown when a problem occurs that is likely
    /// from a programming error.
    /// </summary>
    /// <remarks>This exception is not intended to be presented to the user
    /// and likely indicates a bug.</remarks>
    class InternalException : Exception
    {
        private readonly Criticality _criticality;

        /// <summary>
        /// The <see cref="Exceptions.Criticality"/> of this <see
        /// cref="InternalException"/>.
        /// </summary>
        public Criticality Criticality => _criticality;

        /// <summary>
        /// Initializes an <see cref="InternalException"/>.
        /// </summary>
        /// <param name="criticality">The <see cref="Criticality"/> of the
        /// failure.</param>
        /// <param name="message"><inheritdoc cref="Exception(string?)"
        /// path="/param[@name='message']"/></param>
        public InternalException(Criticality criticality, string? message) : base(message)
        {
            _criticality = criticality;
        }
    }
}
