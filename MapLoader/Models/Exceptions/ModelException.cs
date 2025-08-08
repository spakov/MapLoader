using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.Exceptions
{
    /// <summary>
    /// Base class for exceptions thrown when a <see cref="Model"/>-related
    /// problem occurs.
    /// </summary>
    internal class ModelException : Exception
    {
        private readonly Criticality _criticality;

        /// <summary>
        /// The criticality of the error.
        /// </summary>
        public Criticality Criticality => _criticality;

        /// <summary>
        /// Initializes a <see cref="ModelException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc cref="Criticality"
        /// path="/summary"/></param>
        /// <param name="message">The message to show.</param>
        public ModelException(Criticality criticality, string? message = null) : base(message)
        {
            _criticality = criticality;
        }
    }
}
