using MapLoader.Exceptions;
using MapLoader.Fields.Exceptions.Internal;

namespace MapLoader.Models.Exceptions.Internal
{
    /// <summary>
    /// Represents invoking <see cref="ModelTree.ToJsonSchema"/> without
    /// <c>root</c> = <c>true</c>.
    /// </summary>
    /// <remarks><inheritdoc/></remarks>
    internal class InternalModelToJsonSchemaInvocationException : InternalModelException
    {
        /// <summary>
        /// Initializes an <see
        /// cref="InternalModelToJsonSchemaInvocationException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalFieldException.InternalFieldException"
        /// path="/param[@name='criticality']"/></param>
        public InternalModelToJsonSchemaInvocationException(Criticality criticality) : base(criticality, I18n.Error_Internal_ToJsonSchemaInvocation())
        {
        }
    }
}
