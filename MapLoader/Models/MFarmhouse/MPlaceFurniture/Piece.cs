using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MFarmhouse.MPlaceFurniture
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JFarmhouse.JPlaceFurniture.Piece"/>
    /// </summary>
    internal class Piece : Model
    {
        private const string HoldingDocKey = ".holding";

        /// <summary>
        /// Initializes a <see cref="Piece"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="piece">The <see
        /// cref="JModels.JFarmhouse.JPlaceFurniture.Piece"/> used
        /// to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Piece(ModelTree modelTree, JModels.JFarmhouse.JPlaceFurniture.Piece? piece, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            Add(piece, schema);

            AddModel<JModels.JFarmhouse.JPlaceFurniture.Piece, Piece>(
                "Holding",
                piece?.Holding,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}{HoldingDocKey}"
                },
                preventRecursion: true
            );
        }

        /// <summary>
        /// <inheritdoc cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"/>
        /// </summary>
        /// <remarks>Used to generate the inner (i.e., <c>Holding</c>)
        /// prototype.</remarks>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="schema"><inheritdoc
        /// cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc
        /// cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"
        /// path="/param[@name='postInitValidator']"/></param>
        public Piece(ModelTree modelTree, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            Add(null, schema);
        }

        /// <summary>
        /// Adds fields to the Model that are common to both constructors.
        /// </summary>
        /// <param name="piece"><inheritdoc
        /// cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"
        /// path="/param[@name='piece']"/></param>
        /// <param name="schema"><inheritdoc
        /// cref="Piece(ModelTree,
        /// MapLoader.JModels.JFarmhouse.JPlaceFurniture.Piece?, Schema,
        /// Criticality, Action{Data, string}?)"
        /// path="/param[@name='schema']"/></param>
        public void Add(JModels.JFarmhouse.JPlaceFurniture.Piece? piece, Schema schema)
        {
            AddField<string>(
                "GameItem",
                piece?.GameItem,
                new()
                {
                    IsRequired = true,
                    ItemType = Fields.ItemType.Furniture,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.MapProperty,
                    DocKey = $"{schema.DocKey!.TrimEnd(HoldingDocKey.ToCharArray())}.game-item"
                }
            );

            AddField<int>(
                "Rotations",
                piece?.Rotations,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 0,
                    MinimumValue = 0,
                    MaximumValue = 3,
                    DocKey = $"{schema.DocKey!.TrimEnd(HoldingDocKey.ToCharArray())}.rotations"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "At",
                piece?.At,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey!.TrimEnd(HoldingDocKey.ToCharArray())}.at"
                }
            );
        }
    }
}
