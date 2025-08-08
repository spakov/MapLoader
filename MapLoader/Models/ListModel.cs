namespace MapLoader.Models
{
    /// <summary>
    /// Used to represent presentation of Models in a <see cref="ModelTree"/>'s
    /// children as a list.
    /// </summary>
    internal class ListModel : NullModel
    {
        /// <summary>
        /// Initializes a ListModel, setting its <paramref name="modelTree"/>
        /// to a <see cref="ModelTree"/> and its <see cref="Schema"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="schema"><inheritdoc
        /// path="/param[@name='schema']"/></param>
        public ListModel(ModelTree modelTree, Schema schema) : base(modelTree, schema)
        {
        }
    }
}
