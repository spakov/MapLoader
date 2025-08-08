using System;

namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Base class for exceptions thrown when a <see cref="Field"/>-related
    /// problem occurs.
    /// </summary>
    internal class FieldException : Exception
    {
        /// <summary>
        /// Initializes a <see cref="FieldException"/>.
        /// </summary>
        /// <param name="message"><inheritdoc/></param>
        public FieldException(string? message = null) : base(message is not null ? message : string.Empty)
        {
        }
    }
}
