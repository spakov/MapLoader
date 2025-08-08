namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents an unrecognized item ID associated with a <see
    /// cref="Field"/>'s value when the <see cref="Schema.ItemType"/> property
    /// is set.
    /// </summary>
    internal class FieldItemNotFoundException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldItemNotFoundException"/>.
        /// </summary>
        public FieldItemNotFoundException() : base(I18n.Error_Field_ItemDoesNotExist())
        {
        }
    }
}
