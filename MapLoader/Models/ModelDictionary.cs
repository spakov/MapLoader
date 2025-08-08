using System;
using System.Collections.Generic;

namespace MapLoader.Models
{
    /// <summary>
    /// Dictionary of <see cref="Model"/>s.
    /// </summary>
    /// <remarks>The key is a <see cref="DataHelper.Data"/> path and the value
    /// is the Model.</remarks>
    internal class ModelDictionary : SortedDictionary<string, Model>
    {
        /// <summary>
        /// Initializes a <see cref="ModelDictionary"/>.
        /// </summary>
        public ModelDictionary() : base(StringComparer.OrdinalIgnoreCase)
        {
        }
    }
}
