namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a <see cref="Field"/>'s value being greater than the value
    /// set in the associated <see cref="Schema.MaximumValue"/> property.
    /// </summary>
    internal class FieldValueTooLargeException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldValueTooLargeException"/>.
        /// </summary>
        public FieldValueTooLargeException() : base(I18n.Error_Field_TooHigh())
        {
        }
    }
}
