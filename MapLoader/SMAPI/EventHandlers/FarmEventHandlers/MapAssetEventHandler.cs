using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Maps</c> assets.
    /// </summary>
    internal class MapAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="MapAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public MapAssetEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter($"Maps/{ContentPack.Key}"), PatchMapProperties);
        }

        /// <summary>
        /// Patching map property data on <see
        /// cref="IContentEvents.AssetRequested"/> for
        /// <c>Maps/[contentPack.Key]</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs" path="/summary"/></param>
        private void PatchMapProperties(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(mapProperties =>
                    {
                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            AppendMode.Replace,
                            "IsFarm",
                            true
                        );
                    });

                    e.Edit(PatchMapBuildingsProperties);
                    e.Edit(PatchMapEntryPointsProperties);
                    e.Edit(PatchMapForageProperties);
                }
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// buildings-related map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapBuildingsProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Farm.Buildings", buildings =>
            {
                buildings.IfHas("Farmhouse", farmhouse =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "FarmHouseEntry",
                        string.Join(
                            ' ',
                            farmhouse.As<string>("X", patched: true),
                            farmhouse.As<string>("Y", patched: true)
                        )
                    );
                });

                buildings.IfHas("GrandpaShrine", grandpaShrine =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "GrandpaShrineLocation",
                        string.Join(
                            ' ',
                            grandpaShrine.As<string>("X", patched: true),
                            grandpaShrine.As<string>("Y", patched: true)
                        )
                    );
                });

                buildings.IfHas("Greenhouse", greenhouse =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "GreenhouseLocation",
                        string.Join(
                            ' ',
                            greenhouse.As<string>("X", patched: true),
                            greenhouse.As<string>("Y", patched: true)
                        )
                    );
                });

                buildings.IfHas("PetBowl", petBowl =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "PetBowlLocation",
                        string.Join(
                            ' ',
                            petBowl.As<string>("X", patched: true),
                            petBowl.As<string>("Y", patched: true)
                        )
                    );
                });

                buildings.IfHas("ShippingBin", shippingBin =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "ShippingBinLocation",
                        string.Join(
                            ' ',
                            shippingBin.As<string>("X", patched: true),
                            shippingBin.As<string>("Y", patched: true)
                        )
                    );
                });

                buildings.IfHas("SpouseArea", spouseArea =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "SpouseAreaLocation",
                        string.Join(
                            ' ',
                            spouseArea.As<string>("X", patched: true),
                            spouseArea.As<string>("Y", patched: true)
                        )
                    );
                });
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// entry-points-related map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapEntryPointsProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Farm.EntryPoints", entryPoints =>
            {
                entryPoints.IfHas("Backwoods", backwoods =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "BackwoodsEntry",
                        string.Join(
                            ' ',
                            backwoods.As<string>("X", patched: true),
                            backwoods.As<string>("Y", patched: true)
                        )
                    );
                });

                entryPoints.IfHas("BusStop", busStop =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "BusStopEntry",
                        string.Join(
                            ' ',
                            busStop.As<string>("X", patched: true),
                            busStop.As<string>("Y", patched: true)
                        )
                    );
                });

                entryPoints.IfHas("FarmCave", farmCave =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "FarmCaveEntry",
                        string.Join(
                            ' ',
                            farmCave.As<string>("X", patched: true),
                            farmCave.As<string>("Y", patched: true)
                        )
                    );
                });

                entryPoints.IfHas("Forest", forest =>
                {
                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        AppendMode.Replace,
                        "ForestEntry",
                        string.Join(
                            ' ',
                            forest.As<string>("X", patched: true),
                            forest.As<string>("Y", patched: true)
                        )
                    );
                });

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "WarpTotemEntry",
                    string.Join(
                        ' ',
                        entryPoints.Default(Data.As<string>(".Map.DefaultEntryPoint.X"), path: "WarpTotem.X", patched: true),
                        entryPoints.Default(Data.As<string>(".Map.DefaultEntryPoint.Y"), path: "WarpTotem.Y", patched: true)
                    )
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// farm-specific forage-related map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapForageProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "SpawnBeachFarmForage",
                Data.As<bool>(".Farm.Forage.BeachForage", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "SpawnForestFarmForage",
                Data.As<bool>(".Farm.Forage.ForestForage", patched: true)
            );
        }
    }
}
