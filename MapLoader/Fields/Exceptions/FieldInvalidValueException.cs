namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a <see cref="Field"/>'s value being set to a value that does
    /// not represent a member of the associated
    /// <see cref="Schema.ValidChoices"/> property.
    /// </summary>
    internal class FieldInvalidValueException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldInvalidValueException"/>.
        /// </summary>
        public FieldInvalidValueException() : base(I18n.Error_Field_NotAValidValue())
        {
        }
    }
}
