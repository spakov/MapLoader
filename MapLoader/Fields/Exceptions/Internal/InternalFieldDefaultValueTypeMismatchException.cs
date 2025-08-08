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
    internal class InternalFieldDefaultValueTypeMismatchException : InternalFieldException
    {
        /// <summary>
        /// Initializes an <see
        /// cref="InternalFieldDefaultValueTypeMismatchException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="fieldType">The name of the <see cref="Field"/>'s
        /// type.</param>
        /// <param name="defaultValueName">The name of the <see
        /// cref="Schema"/>'s <see cref="Schema.DefaultValue"/>
        /// property.</param>
        /// <param name="defaultValueType">The name of the type of the
        /// Field's <see cref="Schema.DefaultValue"/> property.</param>
        public InternalFieldDefaultValueTypeMismatchException(Criticality criticality, string fieldType, string defaultValueName, string defaultValueType) : base(criticality, I18n.Error_Internal_DefaultValueTypeMismatch(fieldType, defaultValueName, defaultValueType))
        {
        }
    }
}
