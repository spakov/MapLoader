using MapLoader.Exceptions;
using System;

namespace MapLoader.Fields.Exceptions.Internal
{
    /// <summary>
    /// Represents not setting a <see cref="Schema.DefaultValue"/> on a Field
    /// with <see cref="Schema.IsRequired"/> set to <c>false</c>.
    /// </summary>
    /// <seealso cref="Field.ValidateSchema(Type, Schema)"/>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalFieldDefaultValueRequiredException : InternalFieldException
    {
        /// <summary>
        /// Initializes an <see
        /// cref="InternalFieldDefaultValueRequiredException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="propertyName">The name of the <see cref="Schema"/>
        /// property that caused this exception.</param>
        /// <param name="isRequiredPropertyName">The name of the <see
        /// cref="Schema"/>'s <see cref="Schema.IsRequired"/> property.</param>
        public InternalFieldDefaultValueRequiredException(Criticality criticality, string propertyName, string isRequiredPropertyName) : base(criticality, I18n.Error_Internal_DefaultValueRequired(propertyName, isRequiredPropertyName))
        {
        }
    }
}
