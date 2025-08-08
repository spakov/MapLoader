using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using StardewValley;
using System;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles <see cref="IGameLoopEvents.SaveCreating"/> events.
    /// </summary>
    internal class SaveCreatingEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="SaveCreatingEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public SaveCreatingEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            if (Data.Has(".Map.Outdoors.PlaceFences"))
            {
                Dispatch(new SaveCreatingEventFilter(), OutdoorsPlaceFences);
            }
        }

        /// <summary>
        /// Places fences on the map.
        /// </summary>
        private void OutdoorsPlaceFences(EventArgs? _)
        {
            foreach (Data placeFence in Data.Children(".Map.Outdoors.PlaceFences"))
            {
                StardewValley.Object fence;

                foreach (Data at in placeFence.Children("At"))
                {
                    Rectangle.IterateAction(
                        (x, y) =>
                        {
                            fence = new Fence(
                                new(x, y),
                                placeFence.As<int>("Type", patched: true).ToString(),
                                isGate: placeFence.As<FenceType>("Type").Equals(FenceType.Gate)
                            );

                            try
                            {
                                GameLocation.Objects.Add(
                                    new(x, y),
                                    fence
                                );
                            }
                            catch (ArgumentException)
                            {
                                ContentPack.Warn(
                                    I18n.Warning_Map_Fence_TileAlreadyPopulated(
                                    x, y,
                                    placeFence.As<string>("Type")
                                    )
                                );
                            }
                        },
                        at.As<int>("At.X", patched: true),
                        at.As<int>("At.Y", patched: true),
                        at.As<int>("Width", patched: true),
                        at.As<int>("Height", patched: true)
                    );
                }
            }
        }
    }
}
