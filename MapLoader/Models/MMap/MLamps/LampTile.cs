using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MLamps
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JLamps.LampTile"/>
    /// </summary>
    internal class LampTile : Model
    {
        /// <summary>
        /// Initializes a <see cref="LampTile"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="lampTile">The <see
        /// cref="JModels.JMap.JLamps.LampTile"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public LampTile(ModelTree modelTree, JModels.JMap.JLamps.LampTile? lampTile, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "Layer",
                lampTile?.Layer,
                new()
                {
                    IsRequired = true,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.MapProperty,
                    DocKey = $"{schema.DocKey}.layer"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "At",
                lampTile?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.at"
                }
            );

            AddModel<JModels.JMap.JLamps.TileID, TileID>(
                "TileID",
                lampTile?.TileID,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.tile-id"
                }
            );

            AddField<LightType>(
                "LightType",
                lampTile?.LightType,
                new()
                {
                    IsRequired = false,
                    DefaultValue = LightType.Sconce,
                    ValidChoices = typeof(LightType),
                    DocKey = $"{schema.DocKey}.light-type"
                }
            );
        }
    }
}
