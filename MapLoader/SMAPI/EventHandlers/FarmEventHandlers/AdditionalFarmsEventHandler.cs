using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Events;
using StardewValley.GameData;
using System;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Data/AdditionalFarms</c> asset.
    /// </summary>
    internal class AdditionalFarmsEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="AdditionalFarmsEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public AdditionalFarmsEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter("Data/AdditionalFarms"), PatchFarm);
            Dispatch(new AssetRequestedEventFilter($"Mods/{ContentPack.Key}/Icon"), PatchFarmIcon);
            Dispatch(new AssetRequestedEventFilter($"Mods/{ContentPack.Key}/WorldMap"), PatchFarmWorldMap);
        }

        /// <summary>
        /// Patches the <c>Data/AdditionalFarms</c> asset to add a new farm
        /// type.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchFarm(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        additionalFarmData =>
                        {
                            additionalFarmData.Patch(
                                ContentPack,
                                AssetPatchType.List,
                                AppendMode.Append,
                                ContentPack.Key,
                                new ModFarmType()
                                {
                                    Id = ContentPack.Key,
                                    TooltipStringPath = $"Strings/UI:{ContentPack.Key}",
                                    MapName = ContentPack.Key,
                                    IconTexture = $"Mods/{ContentPack.Key}/Icon",
                                    WorldMapTexture = $"Mods/{ContentPack.Key}/WorldMap",
                                    SpawnMonstersByDefault = Data.As<bool>(".Farm.Game.SpawnMonstersAtNight", patched: true)
                                }
                            );
                        }
                    );
                }
            );
        }

        /// <summary>
        /// Patches in the farm type icon on <see
        /// cref="IContentEvents.AssetRequested"/> for
        /// <c>Mods/[contentPack.Key]/Icon</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchFarmIcon(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    if (Data.Has(".Farm.Icon"))
                    {
                        e.LoadFromModFile<Texture2D>(
                            $"{ContentPack.Payload.AssetsBasePath}/{Data.As<string>(".Farm.Icon", patched: true)}",
                            AssetLoadPriority.Medium
                        );
                    }
                    else
                    {
                        e.LoadFromModFile<Texture2D>(
                            ContentPack.ModAssets.Icon,
                            AssetLoadPriority.Medium
                        );
                    }
                }
            );
        }

        /// <summary>
        /// Patches in the farm type world map image on <see
        /// cref="IContentEvents.AssetRequested"/> for
        /// <c>Mods/[contentPack.Key]/WorldMap</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchFarmWorldMap(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    if (Data.Has(".Farm.WorldMap"))
                    {
                        e.LoadFromModFile<Texture2D>(
                            $"{ContentPack.Payload.AssetsBasePath}/{Data.As<string>(".Farm.WorldMap", patched: true)}",
                            AssetLoadPriority.Medium
                        );
                    }
                    else
                    {
                        e.LoadFromModFile<Texture2D>(
                            ContentPack.ModAssets.WorldMap,
                            AssetLoadPriority.Medium
                        );
                    }
                }
            );
        }
    }
}
