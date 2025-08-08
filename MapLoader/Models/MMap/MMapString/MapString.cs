using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MMapString
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JMapString.MapString"/>
    /// </summary>
    internal class MapString : Model
    {
        /// <summary>
        /// Initializes a <see cref="MapString"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="mapString">The <see
        /// cref="JModels.JMap.JMapString.MapString"/> used to populate this Model
        /// with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public MapString(ModelTree modelTree, JModels.JMap.JMapString.MapString? mapString, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "Key",
                mapString?.Key,
                new()
                {
                    IsRequired = true,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.MapProperty,
                    DocKey = $"{schema.DocKey}.key"
                }
            );

            AddField<string>(
                "Value",
                mapString?.Value,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.value"
                }
            );
        }
    }
}
