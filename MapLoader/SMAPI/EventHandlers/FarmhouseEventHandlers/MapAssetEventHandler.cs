using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;
using System.Collections.Generic;

namespace MapLoader.SMAPI.EventHandlers.FarmhouseEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Maps</c> assets.
    /// </summary>
    internal class MapAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="MapAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmhouseEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmhouseEventHandler"/>.</param>
        public MapAssetEventHandler(FarmhouseEventHandler farmhouseEventHandler) : base(farmhouseEventHandler.RootEventHandler, farmhouseEventHandler.Criticality, farmhouseEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter($"Maps/{ContentPack.Key}"), PatchMapProperties);
        }

        /// <summary>
        /// Patching map property data on <see
        /// cref="IContentEvents.AssetRequested"/> for
        /// <c>Maps/[contentPack.Key]</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchMapProperties(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e => e.Edit(PatchMapFarmhouseProperties)
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// farmhouse-related map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapFarmhouseProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Farmhouse", farmhouse =>
            {
                farmhouse.IfHas("Decor", decor =>
                {
                    decor.IfHas("Flooring", flooring =>
                    {
                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            AppendMode.Replace,
                            "FarmHouseFlooring",
                            flooring.As<string>(patched: true)
                        );
                    });

                    decor.IfHas("Wallpaper", wallpaper =>
                    {
                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            AppendMode.Replace,
                            "FarmHouseWallpaper",
                            wallpaper.As<string>(patched: true)
                        );
                    });
                });

                if (farmhouse.Has("PlaceFurniture.Pieces"))
                {
                    if (Data.As<AppendMode>(".Farmhouse.PlaceFurniture.AppendMode", patched: true).Equals(AppendMode.Replace))
                    {
                        if (mapProperties.AsMap().Data.Properties.ContainsKey("FarmHouseFurniture"))
                        {
                            mapProperties.AsMap().Data.Properties.Remove("FarmHouseFurniture");
                        }
                    }
                }

                farmhouse.IfHas("Gift", gift =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "FarmHouseStarterSeedsPosition",
                        string.Join(
                            ' ',
                            gift.As<int>("At.X", patched: true),
                            gift.As<int>("At.Y", patched: true)
                        )
                    );

                    gift.IfHas("Items", items =>
                    {
                        List<string> gameItems = new();

                        foreach (Data item in items.Children())
                        {
                            gameItems.Add(string.Join(' ', item.As<string>("GameItem", patched: true), item.As<int>("Count", patched: true)));
                        }

                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            gift.As<AppendMode>("AppendMode", patched: true),
                            "FarmHouseStarterGift",
                            string.Join(' ', gameItems)
                        );
                    });
                });
            });
        }
    }
}
