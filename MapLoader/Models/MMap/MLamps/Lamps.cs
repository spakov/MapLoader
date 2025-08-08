using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MMap.MLamps
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JLamps.Lamps"/>
    /// </summary>
    internal class Lamps : Model
    {
        /// <summary>
        /// Initializes a <see cref="Lamps"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="lampTileSettings">The <see
        /// cref="JModels.JMap.JLamps.Lamps"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Lamps(ModelTree modelTree, JModels.JMap.JLamps.Lamps? lampTileSettings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                lampTileSettings?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JMap.JLamps.LampTile, LampTile>(
                "LampTiles",
                lampTileSettings?.LampTiles,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.lamp-tiles"
                }
            );
        }
    }
}
