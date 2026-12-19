using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using StardewValley.GameData.Locations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles events related to the map and map properties.
    /// </summary>
    internal class LocationAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="LocationAssetEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public LocationAssetEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter("Data/Locations"), PatchLocation);
        }

        /// <summary>
        /// Patches in location data on <see
        /// cref="IContentEvents.AssetRequested"/> for <c>Data/Locations</c>.
        /// </summary>
        /// <remarks>Responsible for adding the new <see cref="LocationData"/>
        /// to the asset.</remarks>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchLocation(EventArgs? e)
        {
            string gameLocationKey = Data.Has(".Farm")
                ? $"Farm_{ContentPack.Key}"
                : GameLocationKey;

            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        locationData =>
                        {
                            LocationData map = new();

                            if (!Data.Has(".Farm"))
                            {
                                map.DisplayName = Data.As<string>(".Map.Name", patched: true);
                                map.CreateOnLoad = new()
                                {
                                    AlwaysActive = false,
                                    MapPath = $"Maps/{ContentPack.Key}"
                                };
                            }

                            map.DefaultArrivalTile = new(
                                Data.As<int>(".Map.DefaultEntryPoint.X", patched: true),
                                Data.As<int>(".Map.DefaultEntryPoint.Y", patched: true)
                            );

                            locationData.Patch(
                                ContentPack,
                                AssetPatchType.Dictionary,
                                AppendMode.Append,
                                gameLocationKey,
                                map
                            );

                            Data.IfHas(".Map.Music", music => PatchLocationMusic(map, music));
                            Data.IfHas(".Map.Outdoors", outdoors => PatchLocationOutdoors(map, outdoors));
                        }
                    );
                }
            );
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure location music
        /// settings.
        /// </summary>
        /// <remarks>Also used by <see
        /// cref="FarmhouseEventHandlers.LocationAssetEventHandler"
        /// />.</remarks>
        /// <param name="map">The <see cref="LocationData"/> to
        /// configure.</param>
        /// <param name="music">The <c>Music</c> <see cref="Data"/>
        /// object.</param>
        public void PatchLocationMusic(LocationData map, Data music)
        {
            Data playlist = music.Children("Playlist");

            System.Console.WriteLine($"{map.DisplayName}:");
            int i = 0;

            foreach (Data track in playlist)
            {
                i++;
                map.Music.Add(
                    new()
                    {
                        Track = track.As<string>("AudioCue", patched: true),
                        Condition = $"SYNCED_CHOICE day {ContentPack.Key}_music 1 {playlist.Count} {i}"
                    }
                );
                System.Console.WriteLine($"{map.Music.Last().Track}: {map.Music.Last().Condition}");
            }
            System.Console.WriteLine();

            map.MusicIgnoredInSpring = music.As<bool>("IgnoreDuring.Spring", patched: true);
            map.MusicIgnoredInSummer = music.As<bool>("IgnoreDuring.Summer", patched: true);
            map.MusicIgnoredInFall = music.As<bool>("IgnoreDuring.Fall", patched: true);
            map.MusicIgnoredInWinter = music.As<bool>("IgnoreDuring.Winter", patched: true);
            map.MusicIgnoredInFallDebris = music.As<bool>("IgnoreOnWindyFallDays", patched: true);
            map.MusicIgnoredInRain = music.As<bool>("IgnoreWhileRaining", patched: true);
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure outdoors
        /// location settings.
        /// </summary>
        /// <param name="map">The <see cref="LocationData"/> to
        /// configure.</param>
        /// <param name="outdoors">The <c>Outdoors</c> <see cref="Data"/>
        /// object.</param>
        private static void PatchLocationOutdoors(LocationData map, Data outdoors)
        {
            outdoors.IfHas("ArtifactSpots", artifactSpots => PatchLocationOutdoorsArtifactSpots(map, artifactSpots));
            outdoors.IfHas("Basics", basics => PatchLocationOutdoorsBasics(map, basics));
            outdoors.IfHas("FishingAreas", fishingAreas => PatchLocationOutdoorsFishingAreas(map, fishingAreas));
            outdoors.IfHas("Forage", forage => PatchLocationOutdoorsForage(map, forage));
            outdoors.IfHas("Weeds", weeds => PatchLocationOutdoorsWeeds(map, weeds));
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure artifact
        /// spots.
        /// </summary>
        /// <param name="map"><inheritdoc cref="PatchLocationOutdoors"
        /// path="/param[@name='map']"/></param>
        /// <param name="artifactSpots">The <c>ArtifactSpotsSettings</c>
        /// <see cref="Data"/> object.</param>
        private static void PatchLocationOutdoorsArtifactSpots(LocationData map, Data artifactSpots)
        {
            foreach (Data artifact in artifactSpots.Children("Artifacts"))
            {
                map.ArtifactSpots.Add(
                    new()
                    {
                        ItemId = artifact.As<string>("GameItem", patched: true),
                        Condition = Seasons.ToGameStateQuery(
                            format: "LOCATION_SEASON Here {0}",
                            allFalse: "FALSE",
                            spring: artifact.As<bool>("During.Spring", patched: true),
                            summer: artifact.As<bool>("During.Summer", patched: true),
                            fall: artifact.As<bool>("During.Fall", patched: true),
                            winter: artifact.As<bool>("During.Winter", patched: true)
                        ),
                        Chance = (double)artifact.As<int>("Chance", patched: true) / 100,
                        MinStack = artifact.As<int>("StackSize.Minimum", patched: true),
                        MaxStack = artifact.As<int>("StackSize.Maximum", patched: true)
                    }
                );
            }
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure location
        /// basics.
        /// </summary>
        /// <param name="map"><inheritdoc cref="PatchLocationOutdoors"
        /// path="/param[@name='map']"/></param>
        /// <param name="basics">The <c>Basics</c>
        /// <see cref="Data"/> object.</param>
        private static void PatchLocationOutdoorsBasics(LocationData map, Data basics)
        {
            map.ChanceForClay = (double)basics.As<int>("DigClayChance", patched: true) / 100;
            map.CanHaveGreenRainSpawns = basics.As<bool>("GreenRainSpawns", patched: true);
            map.CanPlantHere = basics.As<bool>("Plantable", patched: true);
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure
        /// fishing-specific properties.
        /// </summary>
        /// <remarks>This was determined through trial and error. The game's
        /// fishing system is <em>complex</em>.</remarks>
        /// <param name="map"><inheritdoc cref="PatchLocationOutdoors"
        /// path="/param[@name='map']"/></param>
        /// <param name="fishingAreas">The <c>FishingAreas</c>
        /// <see cref="Data"/> object.</param>
        private static void PatchLocationOutdoorsFishingAreas(LocationData map, Data fishingAreas)
        {
            string itemID = "LOCATION_FISH {0} BOBBER_X BOBBER_Y WATER_DEPTH";

            Dictionary<string, string> areaNames = new()
            {
                { "DesertFish", "TopPond" },
                { "LakeFish", "Lake" },
                { "OceanFish", "Ocean" },
                { "PondFish", "Pond" },
                { "RiverFish", "River" },
                { "TropicalFish", "Freshwater" }
            };

            Dictionary<string, List<string>> crabPotFishTypes = new()
            {
                { "DesertFish", new() { "freshwater" } },
                { "LakeFish", new() { "freshwater" } },
                { "OceanFish", new() { "ocean" } },
                { "PondFish", new() { "freshwater" } },
                { "RiverFish", new() { "freshwater" } },
                { "TropicalFish", new() { "freshwater" } }
            };

            Dictionary<string, string> locations = new()
            {
                { "DesertFish", "Desert" },
                { "LakeFish", "Mountain" },
                { "OceanFish", "Beach" },
                { "PondFish", "Default" },
                { "RiverFish", "Forest" },
                { "TropicalFish", "IslandWest" }
            };

            Dictionary<string, string> tropicalLocations = new()
            {
                { "DesertFish", "Desert" },
                { "LakeFish", "Mountain" },
                { "OceanFish", "IslandWest" },
                { "PondFish", "Default" },
                { "RiverFish", "Forest" },
                { "TropicalFish", "IslandWest" }
            };

            foreach (string areaName in Enum.GetNames(typeof(FishingAreaType)))
            {
                foreach (Data area in fishingAreas.Children(areaName))
                {
                    map.FishAreas.Add(
                        key: areaNames[areaName],
                        value: new()
                        {
                            Position = new(
                                area.As<int>("At.X", patched: true),
                                area.As<int>("At.Y", patched: true),
                                area.As<int>("Width", patched: true),
                                area.As<int>("Height", patched: true)
                            ),
                            CrabPotFishTypes = crabPotFishTypes[areaName],
                            CrabPotJunkChance = (float)fishingAreas.As<int>("CrabPotJunkChance", patched: true) / 100
                        }
                    );
                }

                map.Fish.Add(
                    new()
                    {
                        FishAreaId = areaNames[areaName],
                            ItemId = string.Format(
                            itemID,
                            fishingAreas.As<bool>("MakeOceanTropical", patched: true)
                                ? tropicalLocations[areaName]
                                : locations[areaName]
                        ),
                        Precedence = fishingAreas.As<string>("DefaultType").Equals(areaNames[areaName])
                            ? 0
                            : -50
                    }
                );
            }

            map.FishAreas.Add(
                key: areaNames[fishingAreas.As<string>("DefaultType", patched: true)],
                value: new()
            );
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure
        /// forage-specific properties.
        /// </summary>
        /// <param name="map"><inheritdoc cref="PatchLocationOutdoors"
        /// path="/param[@name='map']"/></param>
        /// <param name="forage">The <c>Forage</c>
        /// <see cref="Data"/> object.</param>
        private static void PatchLocationOutdoorsForage(LocationData map, Data forage)
        {
            map.MinDailyForageSpawn = forage.As<int>("MinimumPerDay", patched: true);
            map.MaxDailyForageSpawn = forage.As<int>("MaximumPerDay", patched: true);
            map.MaxSpawnedForageAtOnce = forage.As<int>("MaximumOnGround", patched: true);

            foreach (Data item in forage.Children("Items"))
            {
                map.Forage.Add(
                    new()
                    {
                        Id = item.As<string>("GameItem", patched: true),
                        Condition = Seasons.ToGameStateQuery(
                            format: "LOCATION_SEASON Here {0}",
                            allFalse: "FALSE",
                            spring: item.As<bool>("During.Spring", patched: true),
                            summer: item.As<bool>("During.Summer", patched: true),
                            fall: item.As<bool>("During.Fall", patched: true),
                            winter: item.As<bool>("During.Winter", patched: true)
                        ),
                        Chance = (double)item.As<int>("Chance", patched: true) / 100
                    }
                );
            }
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to configure weed-specific
        /// properties.
        /// </summary>
        /// <param name="map"><inheritdoc cref="PatchLocationOutdoors"
        /// path="/param[@name='map']"/></param>
        /// <param name="weeds">The <c>Weeds</c> <see cref="Data"/>
        /// object.</param>
        private static void PatchLocationOutdoorsWeeds(LocationData map, Data weeds)
        {
            map.MinDailyWeeds = weeds.As<int>("MinimumPerDay", patched: true);
            map.MaxDailyWeeds = weeds.As<int>("MaximumPerDay", patched: true);
            map.FirstDayWeedMultiplier = weeds.As<int>("NewYearMultiplier", patched: true);
        }
    }
}
