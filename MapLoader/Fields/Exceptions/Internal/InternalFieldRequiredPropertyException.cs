using MapLoader.Exceptions;
using System;

namespace MapLoader.Fields.Exceptions.Internal
{
    /// <summary>
    /// Represents failing to set a required property within a <see
    /// cref="Schema"/> object.
    /// </summary>
    /// <seealso cref="Field.ValidateSchema(Type, Schema)"/>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalFieldRequiredPropertyException : InternalFieldException
    {
        /// <summary>
        /// Initializes an <see
        /// cref="InternalFieldRequiredPropertyException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="type">The type of the <see cref="Field"/>'s value
        /// associated with a <see cref="Schema"/>.</param>
        /// <param name="propertyName">The name of the <see cref="Schema"/>
        /// property that caused this exception.</param>
        public InternalFieldRequiredPropertyException(Criticality criticality, string type, string propertyName) : base(criticality, I18n.Error_Internal_RequiredProperty(propertyName, type))
        {
        }
    }
}
