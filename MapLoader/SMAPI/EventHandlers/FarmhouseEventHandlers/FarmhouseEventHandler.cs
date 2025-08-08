using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.SMAPI.ContentPacks;
using MapLoader.SMAPI.EventHandlers.MapEventHandlers;
using Microsoft.Xna.Framework;
using StardewModdingAPI.Events;
using StardewValley;

namespace MapLoader.SMAPI.EventHandlers.FarmhouseEventHandlers
{
    /// <summary>
    /// Sets up the farmhouse interior.
    /// </summary>
    internal class FarmhouseEventHandler : ChildEventHandler
    {
        /// <summary>
        /// The ID of the default bed.
        /// </summary>
        private const string DefaultBedId = "2048";

        /// <summary>
        /// Initializes a <see cref="FarmhouseEventHandler"/>.
        /// </summary>
        /// <remarks>Intended to be invoked on <see
        /// cref="IGameLoopEvents.GameLaunched"/>, but after <see
        /// cref="FarmEventHandlers.FarmEventHandler"/> is
        /// initialized.</remarks>
        /// <param name="rootEventHandler">The <see cref="ContentPack"/>'s <see
        /// cref="RootEventHandler"/>.</param>
        /// <param name="mapEventHandler">The <see cref="ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        /// <param name="gameLocationKey"><inheritdoc
        /// path="/param[@name='gameLocationKey']"/></param>
        public FarmhouseEventHandler(RootEventHandler rootEventHandler, MapEventHandler mapEventHandler, string gameLocationKey) : base(rootEventHandler, Criticality.FarmhouseBreaking, gameLocationKey)
        {
            MapAssetEventHandler mapAssetEventHandler = new(this);
            LocationAssetEventHandler locationAssetEventHandler = new(this, mapEventHandler.PatchLocationMusic);
        }

        /// <summary>
        /// Finishes setting up the farmhouse for a new save.
        /// </summary>
        public void FinalizeFarmhouse() => Data.IfHas(".Farmhouse.PlaceFurniture", placeFurniture => PlaceFurniture(placeFurniture));

        /// <summary>
        /// Places furniture in the farmhouse.
        /// </summary>
        /// <param name="placeFurniture">The <c>PlaceFurniture</c>
        /// <see cref="Data"/> object.</param>
        private void PlaceFurniture(Data placeFurniture)
        {
            foreach (Data piece in placeFurniture.Children("Pieces"))
            {
                StardewValley.Objects.Furniture furniture;

                Vector2 tile;
                int rotations;

                tile = new(piece.As<int>("At.X", patched: true), piece.As<int>("At.Y", patched: true));
                rotations = piece.As<int>("Rotations", patched: true);

                furniture = StardewValley.Objects.Furniture.GetFurnitureInstance(piece.As<string>("GameItem", patched: true));

                // Warn the user about bad furniture (but keep it in place)
                if (furniture.DisplayName.Equals(ItemRegistry.GetErrorItemName()))
                {
                    ContentPack.Warn(I18n.Warning_Farmhouse_Furniture_ErrorItem(piece.As<string>("GameItem")));
                }

                furniture.SetPlacement(tile, rotations);
                GameLocation.furniture.Add(furniture);

                // If we placed a bed, move the player to the new bed and get
                // rid of the default bed
                if (furniture.Name.EndsWith("Bed"))
                {
                    Game1.player.position.Set(
                        new Vector2(
                            furniture.TileLocation.X + 1,
                            furniture.TileLocation.Y + 1
                        ) * Game1.tileSize
                    );
                    DeleteDefaultBed();
                }

                piece.IfHas("Holding", holding =>
                {
                    StardewValley.Objects.Furniture heldFurniture;

                    tile = new(holding.As<int>("At.X", patched: true), holding.As<int>("At.Y", patched: true));
                    rotations = holding.As<int>("Rotations", patched: true);

                    heldFurniture = StardewValley.Objects.Furniture.GetFurnitureInstance(holding.As<string>("GameItem", patched: true));
                    heldFurniture.SetPlacement(tile, rotations);

                    GameLocation.furniture.Add(heldFurniture);

                    furniture.heldObject.Value = heldFurniture;
                });
            }
        }

        /// <summary>
        /// Deletes the default bed from the farmhouse.
        /// </summary>
        private void DeleteDefaultBed()
        {
            foreach (StardewValley.Objects.Furniture furniture in GameLocation.furniture)
            {
                if (!furniture.ItemId.Equals(DefaultBedId))
                {
                    continue;
                }

                GameLocation.furniture.Remove(furniture);
                break;
            }
        }
    }
}
