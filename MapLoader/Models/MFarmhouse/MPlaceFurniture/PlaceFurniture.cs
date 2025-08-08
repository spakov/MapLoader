using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MFarmhouse.MPlaceFurniture
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JFarmhouse.JPlaceFurniture.PlaceFurniture"/>
    /// </summary>
    internal class PlaceFurniture : Model
    {
        /// <summary>
        /// Initializes a <see cref="PlaceFurniture"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="placeFurniture">The <see
        /// cref="JModels.JFarmhouse.JPlaceFurniture.PlaceFurniture"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public PlaceFurniture(ModelTree modelTree, JModels.JFarmhouse.JPlaceFurniture.PlaceFurniture? placeFurniture, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<AppendMode>(
                "AppendMode",
                placeFurniture?.AppendMode,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(AppendMode),
                    DocKey = $"{schema.DocKey}.append-mode"
                }
            );

            AddList<JModels.JFarmhouse.JPlaceFurniture.Piece, Piece>(
                "Pieces",
                placeFurniture?.Pieces,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.pieces"
                }
            );
        }
    }
}
