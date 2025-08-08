using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MMap.MLamps
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JLamps.TileID"/>
    /// </summary>
    internal class TileID : Model
    {
        /// <summary>
        /// Initializes a <see cref="TileID"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="dayNightTileID">The <see
        /// cref="JModels.JMap.JLamps.LampTile"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public TileID(ModelTree modelTree, JModels.JMap.JLamps.TileID? dayNightTileID, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "Day",
                dayNightTileID?.Day,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.day"
                }
            );

            AddField<int>(
                "Night",
                dayNightTileID?.Night,
                new()
                {
                    IsRequired = true,
                    MinimumValue = 0,
                    DocKey = $"{schema.DocKey}.night"
                }
            );
        }
    }
}
