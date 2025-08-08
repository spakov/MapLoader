using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;
using System.Collections.Generic;
using xTile;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Maps</c> assets.
    /// </summary>
    internal class MapAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="MapAssetEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public MapAssetEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter($"Maps/{ContentPack.Key}"), LoadMap);
        }

        /// <summary>
        /// Loads the map on <see cref="IContentEvents.AssetRequested"/> for
        /// <c>Maps/[contentPack.Key]</c> and patches map properties.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs" path="/summary"/></param>
        private void LoadMap(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.LoadFromModFile<Map>(
                        $"{ContentPack.Payload.AssetsBasePath}/{Data.As<string>(".Map.MapFile", patched: true)}",
                        AssetLoadPriority.Medium
                    );

                    e.Edit(PatchMapIndoorsProperties);
                    e.Edit(PatchMapLogicProperties);
                    e.Edit(PatchMapOutdoorsProperties);
                    e.Edit(PatchMapOverridesProperties);
                    e.Edit(PatchMapDayNightTileProperties);
                    e.Edit(PatchMapWarpProperties);
                }
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// indoors-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapIndoorsProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "IsGreenhouse",
                Data.As<bool>(".Map.Indoors.IsGreenhouse", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "TreatAsOutdoors",
                Data.As<bool>(".Map.Indoors.TreatAsOutdoors", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "IndoorWater",
                Data.As<bool>(".Map.Indoors.WaterLogic", patched: true)
            );

            PatchMapIndoorsLightingProperties(mapProperties);
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// indoors-lighting-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapIndoorsLightingProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Indoors.Lighting", lighting =>
            {
                lighting.IfHas("AmbientLighting", ambientLighting =>
                {
                    ambientLighting.IfHas("Daytime", daytime =>
                    {
                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            AppendMode.Replace,
                            "AmbientLight",
                            string.Join(
                                ' ',
                                daytime.As<string>("Red", patched: true),
                                daytime.As<string>("Green", patched: true),
                                daytime.As<string>("Blue", patched: true)
                            )
                        );
                    });

                    ambientLighting.IfHas("Nighttime", nighttime =>
                    {
                        mapProperties.Patch(
                            ContentPack,
                            AssetPatchType.MapProperty,
                            AppendMode.Replace,
                            "AmbientNightLight",
                            string.Join(
                                ' ',
                                nighttime.As<string>("Red", patched: true),
                                nighttime.As<string>("Green", patched: true),
                                nighttime.As<string>("Blue", patched: true)
                            )
                        );
                    });
                });

                lighting.IfHas("WindowLights", windowLights =>
                {
                    List<string> windowLight = new();

                    foreach (Data windowLightTile in windowLights.Children("WindowLightTiles"))
                    {
                        windowLight.Add(
                            string.Join(
                                ' ',
                                windowLightTile.As<string>("At.X", patched: true),
                                windowLightTile.As<string>("At.Y", patched: true),
                                windowLightTile.As<int>("LightType", patched: true).ToString()
                            )
                        );
                    }

                    mapProperties.Patch(
                        ContentPack,
                        AssetPatchType.MapProperty,
                        windowLights.As<AppendMode>("AppendMode", patched: true),
                        "WindowLight",
                        string.Join(' ', windowLight)
                    );
                });
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// logic-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapLogicProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "CanCaskHere",
                Data.As<bool>(".Map.Logic.Caskable", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "ViewportFollowPlayer",
                Data.As<bool>(".Map.Logic.KeepPlayerCentered", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "PassOutSafe",
                Data.As<bool>(".Map.Logic.PassOutSafe", patched: true)
            );

            Data.IfHas(".Map.Logic.ScreenshotRegion", screenshotRegion =>
            {
                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "ScreenshotRegion",
                    string.Join(
                        ' ',
                        new List<string>()
                        {
                            screenshotRegion.As<string>("At.X", patched: true),
                            screenshotRegion.As<string>("At.Y", patched: true),
                            (
                                screenshotRegion.As<int>("Width", patched: true)
                                + screenshotRegion.As<int>("At.X")
                            ).ToString(),
                            (
                                screenshotRegion.As<int>("Height", patched: true)
                                + screenshotRegion.As<int>("At.Y")
                            ).ToString()
                        }
                    )
                );
            });

            Data.IfHas(".Map.Logic.ViewportClamp", viewportClamp =>
            {
                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "ViewportClamp",
                    string.Join(
                        ' ',
                        new List<string>()
                        {
                            viewportClamp.As<string>("At.X", patched: true),
                            viewportClamp.As<string>("At.Y", patched: true),
                            (
                                viewportClamp.As<int>("Width", patched: true)
                                + viewportClamp.As<int>("At.X")
                            ).ToString(),
                            (
                                viewportClamp.As<int>("Height", patched: true)
                                + viewportClamp.As<int>("At.Y")
                            ).ToString()
                        }
                    )
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// outdoors-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "Outdoors",
                Data.Has(".Map.Outdoors")
            );

            if (!Data.Has(".Map.Outdoors"))
            {
                return;
            }

            PatchMapOutdoorsBasicsProperties(mapProperties);
            PatchMapOutdoorsDailyStumpsProperties(mapProperties);
            PatchMapOutdoorsDebrisProperties(mapProperties);
            PatchMapOutdoorsGrassProperties(mapProperties);
            PatchMapOutdoorsOutdoorSoundProperties(mapProperties);
            PatchMapOutdoorsQuarryProperties(mapProperties);
            PatchMapOutdoorsTreesProperties(mapProperties);
            PatchMapOutdoorsWeedsProperties(mapProperties);
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// basic outdoors-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsBasicsProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "CanBuildHere",
                Data.As<bool>(".Map.Outdoors.Basics.Buildable", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "AllowGiantCrops",
                Data.As<bool>(".Map.Outdoors.Basics.GiantCrops", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "DirtDecayChance",
                ((double)Data.As<int>(".Map.Outdoors.Basics.DirtDecayChance", patched: true) / 100).ToString()
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// stumps-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsDailyStumpsProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Outdoors.DailyStumps", dailyStumps =>
            {
                List<string> stumps = new();

                foreach (Data stump in dailyStumps.Children("At"))
                {
                    stumps.Add($"{stump.As<string>("X", patched: true)} {stump.As<string>("Y", patched: true)} 3");
                }

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    dailyStumps.As<AppendMode>("AppendMode", patched: true),
                    "Stumps",
                    string.Join(' ', stumps)
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// debris-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsDebrisProperties(IAssetData mapProperties)
        {
            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "SpawnDebrisOnNewMonth",
                Data.As<bool>(".Map.Outdoors.Debris.SpawnOnNewMonth", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "SpawnDebrisOnNewYear",
                Data.As<bool>(".Map.Outdoors.Debris.SpawnOnNewYear", patched: true)
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// grass-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsGrassProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Outdoors.Grass", grass =>
            {
                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "EnableGrassSpread",
                    grass.As<bool>("Spread", patched: true)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "AllowGrassSurviveInWinter",
                    grass.As<bool>("SurviveInWinter", patched: true)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "AllowGrassGrowInWinter",
                    grass.As<bool>("SpreadInWinter", patched: true)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "SpawnGrassFromPathsOnNewYear",
                    grass.As<NewYearSpawnMode>("NewYearSpawnMode", patched: false).Equals(NewYearSpawnMode.Paths)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "SpawnRandomGrassOnNewYear",
                    grass.As<NewYearSpawnMode>("NewYearSpawnMode", patched: true).Equals(NewYearSpawnMode.Random)
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// outdoor-sound-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsOutdoorSoundProperties(IAssetData mapProperties)
        {
            List<string> brookSounds = new();

            Data.IfHas(".Map.Outdoors.OutdoorSounds", outdoorSounds =>
            {
                foreach (Data babblingBrook in outdoorSounds.Children("BabblingBrookSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            babblingBrook.As<string>("X", patched: true),
                            babblingBrook.As<string>("Y", patched: true),
                            "0"
                        )
                    );
                }

                foreach (Data cracklingFire in outdoorSounds.Children("CracklingFireSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            cracklingFire.As<string>("X", patched: true),
                            cracklingFire.As<string>("Y", patched: true),
                            "1"
                        )
                    );
                }

                foreach (Data engine in outdoorSounds.Children("EngineSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            engine.As<string>("X", patched: true),
                            engine.As<string>("Y", patched: true),
                            "2"
                        )
                    );
                }

                foreach (Data cricket in outdoorSounds.Children("CricketSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            cricket.As<string>("X", patched: true),
                            cricket.As<string>("Y", patched: true),
                            "3"
                        )
                    );
                }

                foreach (Data waterfall in outdoorSounds.Children("WaterfallSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            waterfall.As<string>("X", patched: true),
                            waterfall.As<string>("Y", patched: true),
                            "4"
                        )
                    );
                }

                foreach (Data bigWaterfall in outdoorSounds.Children("BigWaterfallSounds"))
                {
                    brookSounds.Add(
                        string.Join(
                            ' ',
                            bigWaterfall.As<string>("X", patched: true),
                            bigWaterfall.As<string>("Y", patched: true),
                            "5"
                        )
                    );
                }

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    outdoorSounds.As<AppendMode>("AppendMode", patched: true),
                    "BrookSounds",
                    string.Join(' ', brookSounds)
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// quarry-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsQuarryProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Outdoors.Quarry.Area", area =>
            {
                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "SpawnMountainFarmOreRect",
                    string.Join(
                        ' ',
                        new List<string>()
                        {
                            area.As<string>("At.X", patched: true),
                            area.As<string>("At.Y", patched: true),
                            area.As<string>("Width", patched: true),
                            area.As<string>("Height", patched: true)
                        }
                    )
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// tree-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsTreesProperties(IAssetData mapProperties)
        {
            Dictionary<string, string> pluralMap = new()
            {
                { "OakTree", "OakTrees" },
                { "MapleTree", "MapleTrees" },
                { "PineTree", "PineTrees" },
                { "PalmTree", "PalmTrees" },
                { "MushroomTree", "MushroomTrees" },
                { "MahoganyTree", "MahoganyTrees" }
            };

            List<string> treesProperty = new();

            Data.IfHas(".Map.Outdoors.Trees", trees =>
            {
                foreach (TreeType treeType in Enum.GetValues(typeof(TreeType)))
                {
                    foreach (Data tree in trees.Children(pluralMap[Enum.GetName(treeType)!]))
                    {
                        treesProperty.Add(
                            string.Join(
                                ' ',
                                new List<string>()
                                {
                                    tree.As<string>("X", patched: true),
                                    tree.As<string>("Y", patched: true),
                                    ((int)treeType).ToString()
                                }
                            )
                        );
                    }
                }

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    trees.As<AppendMode>("AppendMode", patched: true),
                    "Trees",
                    string.Join(' ', treesProperty)
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// weed-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOutdoorsWeedsProperties(IAssetData mapProperties) => mapProperties.Patch(ContentPack, AssetPatchType.MapProperty, AppendMode.Replace, "SkipWeedGrowth", Data.As<bool>(".Map.Outdoors.Weeds.Disable", patched: true));

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// map-overrides-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapOverridesProperties(IAssetData mapProperties)
        {
            if (Data.Has(".Map.Overrides.AlwaysSeason"))
            {
                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    AppendMode.Replace,
                    "SeasonOverride",
                    Data.As<string>(".Map.Overrides.AlwaysSeason", patched: true)
                );
            }

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "ForceSpawnForageables",
                Data.As<bool>(".Map.Overrides.ForageEverywhere", patched: true)
            );

            mapProperties.Patch(
                ContentPack,
                AssetPatchType.MapProperty,
                AppendMode.Replace,
                "ForceAllowTreePlanting",
                Data.As<bool>(".Map.Overrides.TreesPlantableEverywhere", patched: true)
            );
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// day-and-night-tile-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapDayNightTileProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Lamps", lamps =>
            {
                List<string> dayTiles = new();
                List<string> nightTiles = new();
                List<string> lights = new();

                foreach (Data lampTile in lamps.Children("LampTiles"))
                {
                    dayTiles.Add(
                        string.Join(
                            ' ',
                            lampTile.As<string>("Layer", patched: true),
                            lampTile.As<string>("At.X", patched: true),
                            lampTile.As<string>("At.Y", patched: true),
                            lampTile.As<string>("TileID.Day", patched: true)
                        )
                    );

                    nightTiles.Add(
                        string.Join(
                            ' ',
                            lampTile.As<string>("Layer", patched: true),
                            lampTile.As<string>("At.X", patched: true),
                            lampTile.As<string>("At.Y", patched: true),
                            lampTile.As<string>("TileID.Night", patched: true)
                        )
                    );

                    lights.Add(
                        string.Join(
                            ' ',
                            lampTile.As<string>("At.X", patched: true),
                            lampTile.As<string>("At.Y", patched: true),
                            lampTile.As<int>("LightType", patched: true).ToString()
                        )
                    );
                }

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    lamps.As<AppendMode>("AppendMode", patched: true),
                    "DayTiles",
                    string.Join(' ', dayTiles)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    lamps.As<AppendMode>("AppendMode", patched: true),
                    "NightTiles",
                    string.Join(' ', nightTiles)
                );

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    lamps.As<AppendMode>("AppendMode", patched: true),
                    "Light",
                    string.Join(' ', lights)
                );
            });
        }

        /// <summary>
        /// Patches the <c>Maps/[contentPack.Key]</c> asset to configure
        /// warp-specific map properties.
        /// </summary>
        /// <param name="mapProperties"><c>Maps/[contentPack.Key]</c>.</param>
        private void PatchMapWarpProperties(IAssetData mapProperties)
        {
            Data.IfHas(".Map.Warps", warps =>
            {
                List<string> warpValues = new();

                foreach (Data warpLocation in warps.Children("WarpLocations"))
                {
                    foreach (Data warpPair in warpLocation.Children("WarpPairs"))
                    {
                        warpValues.Add(
                            string.Join(
                                ' ',
                                warpPair.As<string>("From.X", patched: true),
                                warpPair.As<string>("From.Y", patched: true),
                                warpLocation.As<string>("To", patched: true),
                                warpPair.As<string>("To.X", patched: true),
                                warpPair.As<string>("To.Y", patched: true)
                            )
                        );
                    }
                }

                mapProperties.Patch(
                    ContentPack,
                    AssetPatchType.MapProperty,
                    warps.As<AppendMode>("AppendMode", patched: true),
                    "Warp",
                    string.Join(' ', warpValues)
                );
            });
        }
    }
}
