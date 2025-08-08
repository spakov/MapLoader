namespace MapLoader.Models
{
    /// <summary>
    /// Used briefly as a placeholder in a <see cref="ModelTree"/> before a
    /// Model has been associated with it.
    /// </summary>
    /// <remarks>Also used as the model of a root <see
    /// cref="ModelTree"/>.</remarks>
    internal class NullModel : Model
    {
        /// <summary>
        /// Initializes a <see cref="NullModel"/>, setting its
        /// <paramref name="modelTree"/> to a <see cref="ModelTree"/> and its
        /// <see cref="Schema"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="schema"><inheritdoc
        /// path="/param[@name='schema']"/></param>
        public NullModel(ModelTree modelTree, Schema schema) : base(modelTree, schema, MapLoader.Exceptions.Criticality.NonBreaking, postInitValidator: null)
        {
        }
    }
}
