namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a missing audio cue associated with a <see cref="Field"/>'s
    /// value when the <see cref="Schema.IsAudioCue"/> property is <c>true</c>.
    /// </summary>
    internal class FieldAudioCueNotFoundException : FieldException
    {
        /// <summary>
        /// Initializes a <see cref="FieldAudioCueNotFoundException"/>.
        /// </summary>
        public FieldAudioCueNotFoundException() : base(I18n.Error_Field_AudioCueDoesNotExist())
        {
        }
    }
}
