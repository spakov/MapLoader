using MapLoader.Exceptions;

namespace MapLoader.DataHelper.Exceptions
{
    /// <summary>
    /// Represents an invalid cast within a <see cref="Data"/> object.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalDataInvalidCastException : InternalDataException
    {
        /// <summary>
        /// Initializes an <see cref="InternalDataInvalidCastException"/>.
        /// </summary>
        /// <remarks>Represents the case in which the requested type is
        /// unsupported.</remarks>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataException.InternalDataException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="requestedType">The type that was requested.</param>
        public InternalDataInvalidCastException(Criticality criticality, string requestedType) : base(criticality, I18n.Error_Internal_InvalidCast_Data_Unsupported(requestedType))
        {
        }

        /// <summary>
        /// <inheritdoc
        /// cref="InternalDataInvalidCastException(Criticality, string)"
        /// path="/summary"/>
        /// </summary>
        /// <remarks>Represents the case in which the requested type could not
        /// be cast to from the source type.</remarks>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalDataInvalidCastException(Criticality, string)"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="type">The type of the source value.</param>
        /// <param name="requestedType"><inheritdoc
        /// cref="InternalDataInvalidCastException(Criticality, string)"
        /// path="/param[@name='requestedType']"/></param>
        public InternalDataInvalidCastException(Criticality criticality, string type, string requestedType) : base(criticality, I18n.Error_Internal_InvalidCast_Data(type, requestedType))
        {
        }
    }
}
