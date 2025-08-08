namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents the occurrence of illegal characters within a
    /// <see cref="Field"/>'s value when the
    /// <see cref="Schema.IllegalCharacters"/> property is set.
    /// </summary>
    internal class FieldIllegalCharactersException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldIllegalCharactersException"/>.
        /// </summary>
        /// <param name="illegalCharacter">The illegal character that caused
        /// this exception.</param>
        public FieldIllegalCharactersException(char illegalCharacter) : base(I18n.Error_Field_ContainsProhibitedCharacter(illegalCharacter))
        {
        }
    }
}
