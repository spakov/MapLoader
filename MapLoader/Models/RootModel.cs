using MapLoader.Exceptions;
using MapLoader.JModels;

namespace MapLoader.Models
{
    /// <summary>
    /// Represents a root-level <see cref="Model"/> that is never referenced by
    /// other Models.
    /// </summary>
    /// <remarks><see cref="RootModel{T}"/>s are responsible for initiating
    /// JSON deserialization.</remarks>
    internal abstract class RootModel<T> : Model where T : JModel
    {
        /// <summary>
        /// Initializes a <see cref="RootModel{T}"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="file">The JSON file to read from, or <c>null</c> if
        /// this is a prototype.</param>
        /// <seealso cref="JsonUtil.Json"/>
        protected RootModel(ModelTree modelTree, Schema schema, Criticality criticality, string? file) : base(modelTree, schema, criticality, postInitValidator: null)
        {
            if (!schema.IsPrototype)
            {
                Add(ModelTree.DeserializeJson<T>(file!, criticality), schema);
            }
            else
            {
                Add(jModel: null, schema);
            }
        }

        /// <summary>
        /// Adds fields to the Model.
        /// </summary>
        /// <param name="jModel">The <see cref="JModel"/> used
        /// to populate this Model with data.</param>
        /// <param name="schema">The <see cref="Schema"/> to use to add Fields
        /// to this Model.</param>
        protected abstract void Add(T? jModel, Schema schema);
    }
}
