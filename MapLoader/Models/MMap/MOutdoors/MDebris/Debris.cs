using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MDebris
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JDebris.Debris"/>
    /// </summary>
    internal class Debris : Model
    {
        /// <summary>
        /// Initializes a <see cref="Debris"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="debris">The <see
        /// cref="JModels.JMap.JOutdoors.JDebris.Debris"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Debris(ModelTree modelTree, JModels.JMap.JOutdoors.JDebris.Debris? debris, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "SpawnOnNewMonth",
                debris?.SpawnOnNewMonth,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.spawn-on-new-month"
                }
            );

            AddField<bool>(
                "SpawnOnNewYear",
                debris?.SpawnOnNewYear,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = $"{schema.DocKey}.spawn-on-new-year"
                }
            );
        }
    }
}
