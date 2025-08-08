using MapLoader.Exceptions;
using System;

namespace MapLoader.Fields.Exceptions.Internal
{
    /// <summary>
    /// Represents setting multiple <see cref="Schema"/> properties on a Field
    /// that are mutually exclusive.
    /// </summary>
    /// <seealso cref="Field.ValidateSchema(Type, Schema)"/>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalFieldMutexPropertyException : InternalFieldException
    {
        /// <summary>
        /// Initializes an <see cref="InternalFieldMutexPropertyException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="propertyNames">A list of names of the <see
        /// cref="Schema"/> properties that caused this exception.</param>
        public InternalFieldMutexPropertyException(Criticality criticality, string propertyNames) : base(criticality, I18n.Error_Internal_MutexProperty(propertyNames))
        {
        }
    }
}
