using System;
using System.Collections.Generic;

namespace MapLoader.Fields
{
    /// <summary>
    /// A sorted dictionary of <see cref="Field"/>s.
    /// </summary>
    /// <remarks>The key is a <see cref="DataHelper.Data"/> path and the value
    /// is the Field.</remarks>
    internal class FieldDictionary : SortedDictionary<string, Field>
    {
        /// <summary>
        /// Initializes a <see cref="FieldDictionary"/>.
        /// </summary>
        public FieldDictionary() : base(StringComparer.OrdinalIgnoreCase)
        {
        }
    }
}
