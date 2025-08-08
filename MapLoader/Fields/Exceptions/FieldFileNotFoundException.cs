namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a missing file associated with a <see cref="Field"/>'s
    /// value when the <see cref="Schema.IsFile"/> property is <c>true</c>.
    /// </summary>
    internal class FieldFileNotFoundException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldFileNotFoundException"/>.
        /// </summary>
        public FieldFileNotFoundException() : base(I18n.Error_Field_FileDoesNotExist())
        {
        }
    }
}
