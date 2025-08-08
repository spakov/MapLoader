using MapLoader.DataHelper.Exceptions;

namespace MapLoader.Fields
{
    /// <summary>
    /// Represents a <see cref="Schema.DefaultValue"/> that is essentially a
    /// "don't care," for when it is handled entirely by custom mod logic
    /// rather than relying on the default logic.
    /// </summary>
    /// <remarks>
    /// <para><see cref="Schema"/> documentation omits output for <see
    /// cref="NullDefaultValue"/>s, so <see cref="Schema.DocKey"/> strings are
    /// expected to address them using words.</para>
    /// <para>The onus is on you to use Fields with a <see
    /// cref="NullDefaultValue"/> carefully; using <see
    /// cref="DataHelper.Data.As"/> on these will result in a thrown <see
    /// cref="InternalDataInvalidCastException"/>. Use <see
    /// cref="DataHelper.Data.Has"/> first.</para>
    /// </remarks>
    internal class NullDefaultValue
    {
    }
}
