namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a <see cref="Field"/>'s value being less than the value
    /// set in the associated <see cref="Schema.MinimumValue"/> property.
    /// </summary>
    internal class FieldValueTooSmallException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldValueTooSmallException"/>.
        /// </summary>
        public FieldValueTooSmallException() : base(I18n.Error_Field_TooLow())
        {
        }
    }
}
