namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a required <see cref="Field"/>'s value not being set, as
    /// dictated by the associated <see cref="Schema.IsRequired"/> property
    /// being set to <c>true</c>.
    /// </summary>
    internal class FieldValueRequiredException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldValueRequiredException"/>.
        /// </summary>
        public FieldValueRequiredException() : base(I18n.Error_Field_ValueIsRequired())
        {
        }
    }
}
