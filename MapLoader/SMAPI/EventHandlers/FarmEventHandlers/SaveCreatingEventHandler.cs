using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using Microsoft.Xna.Framework;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Extensions;
using StardewValley.Monsters;
using StardewValley.Triggers;
using System;
using System.Collections.Generic;
using xTile.Layers;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles <see cref="IGameLoopEvents.SaveCreating"/> events.
    /// </summary>
    internal class SaveCreatingEventHandler : ChildEventHandler
    {
        private List<Vector2>? _slimeHutchSafeTiles;

        /// <summary>
        /// Initializes a <see cref="SaveCreatingEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public SaveCreatingEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            if (Data.Has(".Farm.PlaceBuildings"))
            {
                Dispatch(new SaveCreatingEventFilter(), PlaceBuildings);
            }
        }

        /// <summary>
        /// Places buildings on the farm.
        /// </summary>
        private void PlaceBuildings(EventArgs? _)
        {
            Dictionary<string, string> pluralMap = new()
            {
                { "Barn", "Barns" },
                { "BigBarn", "BigBarns" },
                { "BigCoop", "BigCoops" },
                { "BigShed", "BigSheds" },
                { "Coop", "Coops" },
                { "DeluxeBarn", "DeluxeBarns" },
                { "DeluxeCoop", "DeluxeCoops" },
                { "FishPond", "FishPonds" },
                { "JunimoHut", "JunimoHuts" },
                { "Mill", "Mills" },
                { "Shed", "Sheds" },
                { "Silo", "Silos" },
                { "SlimeHutch", "SlimeHutches" },
                { "Well", "Wells" }
            };

            Dictionary<string, string> animalBuildings = new()
            {
                { "Barn", "Barn" },
                { "BigBarn", "Big Barn" },
                { "BigCoop", "Big Coop" },
                { "Coop", "Coop" },
                { "DeluxeBarn", "Deluxe Barn" },
                { "DeluxeCoop", "Deluxe Coop" }
            };

            Dictionary<string, string> basicBuildings = new()
            {
                { "BigShed", "Big Shed" },
                { "JunimoHut", "Junimo Hut" },
                { "Mill", "Mill" },
                { "Shed", "Shed" },
                { "Silo", "Silo" },
                { "Well", "Well" }
            };

            Dictionary<string, string> fishBuildings = new()
            {
                { "FishPond", "Fish Pond" }
            };

            Dictionary<string, string> slimeBuildings = new()
            {
                { "SlimeHutch", "Slime Hutch" }
            };

            Dictionary<string, string> trivialBuildings = new()
            {
                { "DesertObelisk", "Desert Obelisk" },
                { "EarthObelisk", "Earth Obelisk" },
                { "GoldClock", "Gold Clock" },
                { "IslandObelisk", "Island Obelisk" },
                { "Stable", "Stable" },
                { "WaterObelisk", "Water Obelisk" }
            };

            Data.IfHas(".Farm.PlaceBuildings", placeBuildings =>
            {
                foreach (string animalBuildingKey in animalBuildings.Keys)
                {
                    foreach (Data animalBuilding in placeBuildings.Children(pluralMap[animalBuildingKey]))
                    {
                        ConstructAnimalBuilding(animalBuilding, animalBuildings[animalBuildingKey]);
                    }
                }

                foreach (string basicBuildingKey in basicBuildings.Keys)
                {
                    foreach (Data basicBuilding in placeBuildings.Children(pluralMap[basicBuildingKey]))
                    {
                        ConstructBasicBuilding(basicBuilding, basicBuildings[basicBuildingKey]);
                    }
                }

                foreach (string fishBuildingKey in fishBuildings.Keys)
                {
                    foreach (Data fishBuilding in placeBuildings.Children(pluralMap[fishBuildingKey]))
                    {
                        ConstructFishBuilding(fishBuilding, fishBuildings[fishBuildingKey]);
                    }
                }

                foreach (string slimeBuildingKey in slimeBuildings.Keys)
                {
                    foreach (Data slimeBuilding in placeBuildings.Children(pluralMap[slimeBuildingKey]))
                    {
                        ConstructSlimeBuilding(slimeBuilding, slimeBuildings[slimeBuildingKey]);
                    }
                }

                foreach (string trivialBuildingKey in trivialBuildings.Keys)
                {
                    placeBuildings.IfHas(trivialBuildingKey, trivialBuilding => ConstructBasicBuilding(trivialBuilding, trivialBuildings[trivialBuildingKey]));
                }
            });
        }

        /// <summary>
        /// Constructs an animal building (Barn, Coop, etc.).
        /// </summary>
        /// <param name="animalBuilding">A <see cref="Data"/> object for the animal
        /// building.</param>
        /// <param name="buildingType">The game building type.</param>
        private void ConstructAnimalBuilding(Data animalBuilding, string buildingType)
        {
            Building? building = ConstructBasicBuilding(animalBuilding, buildingType);

            if (building is not null)
            {
                ConstructAnimals(animalBuilding, (AnimalHouse)building.GetIndoors());
            }
        }

        /// <summary>
        /// Constructs animals and adds them to an animal building.
        /// </summary>
        /// <param name="animalBuilding"><inheritdoc
        /// cref="ConstructAnimalBuilding"
        /// path="/param[@name='animalBuilding']"/></param>
        /// <param name="indoors">The indoors <see cref="GameLocation"/> of the
        /// animal building.</param>
        private static void ConstructAnimals(Data animalBuilding, AnimalHouse indoors)
        {
            Dictionary<string, string> pluralMap = new()
            {
                { "BlueChicken", "BlueChickens" },
                { "BrownChicken", "BrownChickens" },
                { "BrownCow", "BrownCows" },
                { "Dinosaur", "Dinosaurs" },
                { "Duck", "Ducks" },
                { "Goat", "Goats" },
                { "GoldenChicken", "GoldenChickens" },
                { "Ostrich", "Ostriches" },
                { "Pig", "Pigs" },
                { "Rabbit", "Rabbits" },
                { "Sheep", "Sheep" },
                { "VoidChicken", "VoidChickens" },
                { "WhiteChicken", "WhiteChickens" },
                { "WhiteCow", "WhiteCows" }
            };

            Dictionary<string, string> animals = new()
            {
                { "BlueChicken", "Blue Chicken" },
                { "BrownChicken", "Brown Chicken" },
                { "BrownCow", "Brown Cow" },
                { "Dinosaur", "Dinosaur" },
                { "Duck", "Duck" },
                { "Goat", "Goat" },
                { "GoldenChicken", "Golden Chicken" },
                { "Ostrich", "Ostrich" },
                { "Pig", "Pig" },
                { "Rabbit", "Rabbit" },
                { "Sheep", "Sheep" },
                { "VoidChicken", "Void Chicken" },
                { "WhiteChicken", "White Chicken" },
                { "WhiteCow", "White Cow" }
            };

            foreach (string animalKey in animals.Keys)
            {
                foreach (Data animal in animalBuilding.Children(pluralMap[animalKey]))
                {
                    indoors.adoptAnimal(
                        new(
                            animals[animalKey],
                            Game1.Multiplayer.getNewID(),
                            Game1.player.UniqueMultiplayerID
                        )
                        {
                            Name = animal.As<string>("Name", patched: true)
                        }
                    );
                }
            }
        }

        /// <summary>
        /// Constructs a fish pond.
        /// </summary>
        /// <param name="fishBuilding">A <see cref="Data"/> object for the fish
        /// pond.</param>
        /// <param name="buildingType">The game building type.</param>
        private void ConstructFishBuilding(Data fishBuilding, string buildingType)
        {
            Building? building = ConstructBasicBuilding(fishBuilding, buildingType);

            if (building is not null)
            {
                ConstructFish(fishBuilding, (FishPond)building);
            }
        }

        /// <summary>
        /// Constructs a fish and adds it to a fish pond.
        /// </summary>
        /// <param name="fishBuilding"><inheritdoc
        /// cref="ConstructFishBuilding"
        /// path="/param[@name='animalBuilding']"/></param>
        /// <param name="fishPond">The indoors <see cref="GameLocation"/> of
        /// the fish pond.</param>
        private void ConstructFish(Data fishBuilding, FishPond fishPond)
        {
            fishPond.fishType.Value = fishBuilding.As<string>("Fish.Item", patched: true);
            fishPond.currentOccupants.Value = 1;
            fishPond.UpdateMaximumOccupancy();

            if (fishPond.GetFishObject().DisplayName.Equals(ItemRegistry.GetErrorItemName()))
            {
                ContentPack.Warn(
                    I18n.Warning_Farm_Fish_ErrorItem(
                        fishBuilding.As<string>("Fish.Item")
                    )
                );

                return;
            }

            int oldPopulation;

            for (int i = 1; i < fishBuilding.As<int>("Fish.Count", patched: true); i++)
            {
                oldPopulation = fishPond.FishCount;
                fishPond.SpawnFish();

                if (fishPond.FishCount == oldPopulation)
                {
                    ContentPack.Warn(
                        I18n.Warning_Farm_Fish_TooMany(
                            requestedCount: fishBuilding.As<string>("Fish.Count"),
                            maxCount: fishPond.FishCount
                        )
                    );

                    return;
                }
            }
        }

        /// <summary>
        /// Constructs a slime hutch.
        /// </summary>
        /// <param name="slimeBuilding">A <see cref="Data"/> object for the
        /// slime hutch.</param>
        /// <param name="buildingType">The game building type.</param>
        private void ConstructSlimeBuilding(Data slimeBuilding, string buildingType)
        {
            Building? building = ConstructBasicBuilding(slimeBuilding, buildingType);

            if (building is not null)
            {
                if (slimeBuilding.As<bool>("SkipEvent", patched: true))
                {
                    if (!TriggerActionManager.TryRunAction("MarkEventSeen Current 690006 true", out string error, out Exception e))
                    {
                        ContentPack.Warn(
                            I18n.Warning_Farm_SlimeHutch_EventNotSkipped()
                        );
                    }
                }

                ConstructSlimes(slimeBuilding, building.GetIndoors());
            }
        }

        /// <summary>
        /// Constructs slimes and adds them to a slime hutch.
        /// </summary>
        /// <remarks>This was created through extensive game source code
        /// inspection, particularly the game's
        /// <c>GreenSlime.GreenSlime(Vector2, int)</c>,
        /// <c>MineShaft.populateLevel()</c>, and
        /// <c>MineShaft.getMonsterForThisLevel(int, int, int)</c>.</remarks>
        /// <param name="slimeBuilding"><inheritdoc
        /// cref="ConstructSlimeBuilding"
        /// path="/param[@name='slimeBuilding']"/></param>
        /// <param name="indoors">The indoors <see cref="GameLocation"/> of the
        /// animal building.</param>
        private void ConstructSlimes(Data slimeBuilding, GameLocation indoors)
        {
            Dictionary<string, string> pluralMap = new()
            {
                { "BlackSlime", "BlackSlimes" },
                { "BlueSlime", "BlueSlimes" },
                { "CopperSlime", "CopperSlimes" },
                { "DiamondSlime", "DiamondSlimes" },
                { "GoldSlime", "GoldSlimes" },
                { "GreenSlime", "GreenSlimes" },
                { "IronSlime", "IronSlimes" },
                { "PrismaticSlime", "PrismaticSlimes" },
                { "PurpleSlime", "PurpleSlimes" },
                { "RedSlime", "RedSlimes" },
                { "SeaSlime", "SeaSlimes" },
                { "TigerSlime", "TigerSlimes" },
                { "YellowSlime", "YellowSlimes" },
            };

            Dictionary<string, SlimeColor> slimes = new()
            {
                {
                    "BlackSlime",
                    new RegularColorRangesAndSpecialColorSlimeColor(
                        redRange: new(0, 80),
                        greenRange: new(0, 80),
                        blueRange: new(0, 80),
                        specialColor: new Color(0, 0, 0) * 0.7f
                    )
                },
                {
                    "BlueSlime",
                    new MineLevelSlimeColor(
                        mineLevel: 79
                    )
                },
                {
                    "CopperSlime",
                    new RangeSlimeColor(
                        minimum: 120,
                        maximum: 200
                    )
                },
                {
                    "DiamondSlime",
                    new ColorSlimeColor(
                        color: new Color(255, 255, 255)
                    )
                },
                {
                    "GoldSlime",
                    new ColorSlimeColor(
                        color: new Color(255, 255, 50)
                    )
                },
                {
                    "GreenSlime",
                    new MineLevelAndSpecialColorSlimeColor(
                        mineLevel: 39,
                        specialColor: new Color(205, 255, 0) * 0.7f
                    )
                },
                {
                    "IronSlime",
                    new RangeSlimeColor(
                        minimum: 120,
                        maximum: 200
                    )
                },
                {
                    "PrismaticSlime",
                    new NullSlimeColor()
                },
                {
                    "PurpleSlime",
                    new MineLevelSlimeColor(
                        mineLevel: 129
                    )
                },
                {
                    "RedSlime",
                    new MineLevelSlimeColor(
                        mineLevel: 119
                    )
                },
                {
                    "SeaSlime",
                    new MineLevelSlimeColor(
                        mineLevel: 9999899
                    )
                },
                {
                    "TigerSlime",
                    new NullSlimeColor()
                },
                {
                    "YellowSlime",
                    new RegularColorAndSpecialColorSlimeColor(
                        regularColor: new Color(205, 255, 0),
                        specialColor: new Color(205, 255, 0) * 0.7f
                    )
                }
            };

            Layer buildingsLayer;
            Layer frontLayer;

            try
            {
                buildingsLayer = indoors.Map.RequireLayer("Buildings");
            }
            catch (KeyNotFoundException)
            {
                ContentPack.Warn(
                    I18n.Warning_Farm_SlimeHutch_NoLayer("Buildings")
                );

                return;
            }

            try
            {
                frontLayer = indoors.Map.RequireLayer("Front");
            }
            catch (KeyNotFoundException)
            {
                ContentPack.Warn(
                    I18n.Warning_Farm_SlimeHutch_NoLayer("Front")
                );

                return;
            }

            _slimeHutchSafeTiles = new();

            for (int i = 0; i < buildingsLayer.LayerWidth; i++)
            {
                for (int j = 0; j < buildingsLayer.LayerHeight; j++)
                {
                    if (
                        !(
                            indoors.hasTileAt(i, j, "Buildings")
                            || indoors.hasTileAt(i, j, "Front")
                            || indoors.isObjectAtTile(i, j)
                        )
                    )
                    {
                        _slimeHutchSafeTiles.Add(new(i * Game1.tileSize, j * Game1.tileSize));
                    }
                }
            }

            foreach (string slimeKey in slimes.Keys)
            {
                foreach (Data slime in slimeBuilding.Children(pluralMap[slimeKey]))
                {
                    GreenSlime? greenSlime = null;
                    Vector2 position = PickRandomSlimeHutchTile();

                    if (slimes[slimeKey].GetType().Equals(typeof(NullSlimeColor)))
                    {
                        greenSlime = new(position);

                        if (slimeKey.Equals("PrismaticSlime"))
                        {
                            greenSlime.makePrismatic();
                        }

                        if (slimeKey.Equals("TigerSlime"))
                        {
                            greenSlime.makeTigerSlime();
                        }

                        greenSlime.hasSpecialItem.Value = slime.As<bool>("ForceSpecial", patched: true);
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(MineLevelSlimeColor)))
                    {
                        MineLevelSlimeColor slimeColor = (MineLevelSlimeColor)slimes[slimeKey];

                        greenSlime = new(position, slimeColor.MineLevel);

                        greenSlime.hasSpecialItem.Value = slime.As<bool>("ForceSpecial", patched: true);
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(ColorSlimeColor)))
                    {
                        ColorSlimeColor slimeColor = (ColorSlimeColor)slimes[slimeKey];

                        greenSlime = new(position, slimeColor.Color);

                        if (slimeKey.Equals("GoldSlime"))
                        {
                            greenSlime.objectsToDrop.Add("GoldCoin");

                            while (Game1.random.NextDouble() < 0.65)
                            {
                                greenSlime.objectsToDrop.Add("GoldCoin");
                            }
                        }

                        greenSlime.hasSpecialItem.Value = slime.As<bool>("ForceSpecial", patched: true);
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(RegularColorAndSpecialColorSlimeColor)))
                    {
                        RegularColorAndSpecialColorSlimeColor slimeColor = (RegularColorAndSpecialColorSlimeColor)slimes[slimeKey];

                        if (!slime.As<bool>("ForceSpecial", patched: true))
                        {
                            greenSlime = new(position, slimeColor.RegularColor);
                        }
                        else
                        {
                            greenSlime = new(position, slimeColor.SpecialColor);
                            greenSlime.hasSpecialItem.Value = true;
                        }
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(RangeSlimeColor)))
                    {
                        RangeSlimeColor slimeColor = (RangeSlimeColor)slimes[slimeKey];

                        // The special "mine level" for the Quarry Mine
                        greenSlime = new(position, 77377);

                        if (slimeKey.Equals("CopperSlime"))
                        {
                            int red = Game1.random.Next(
                                slimeColor.Minimum,
                                slimeColor.Maximum
                            );

                            greenSlime.color.Value = new Color(red, red / 2, red / 4);

                            while (Game1.random.NextDouble() < 0.33)
                            {
                                greenSlime.objectsToDrop.Add("378");
                            }

                            greenSlime.Health /= 2;
                            greenSlime.speed += 2;
                        }

                        if (slimeKey.Equals("IronSlime"))
                        {
                            int baseColor = Game1.random.Next(
                                slimeColor.Minimum,
                                slimeColor.Maximum
                            );

                            greenSlime.color.Value = new Color(baseColor, baseColor, baseColor);

                            while (Game1.random.NextDouble() < 0.33)
                            {
                                greenSlime.objectsToDrop.Add("380");
                            }

                            greenSlime.speed = 1;
                        }

                        greenSlime.hasSpecialItem.Value = slime.As<bool>("ForceSpecial", patched: true);
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(MineLevelAndSpecialColorSlimeColor)))
                    {
                        MineLevelAndSpecialColorSlimeColor slimeColor = (MineLevelAndSpecialColorSlimeColor)slimes[slimeKey];

                        greenSlime = new(position, slimeColor.MineLevel);

                        greenSlime.hasSpecialItem.Value = slime.As<bool>("ForceSpecial", patched: true);

                        if (greenSlime.hasSpecialItem.Value)
                        {
                            greenSlime.color.Value = slimeColor.SpecialColor;
                        }
                    }

                    if (slimes[slimeKey].GetType().Equals(typeof(RegularColorRangesAndSpecialColorSlimeColor)))
                    {
                        RegularColorRangesAndSpecialColorSlimeColor slimeColor = (RegularColorRangesAndSpecialColorSlimeColor)slimes[slimeKey];

                        if (!slime.As<bool>("ForceSpecial", patched: true))
                        {
                            greenSlime = new(
                                position,
                                new Color(
                                    Game1.random.Next(
                                        slimeColor.RedRange.Minimum,
                                        slimeColor.RedRange.Maximum
                                    ),
                                    Game1.random.Next(
                                        slimeColor.GreenRange.Minimum,
                                        slimeColor.GreenRange.Maximum
                                    ),
                                    Game1.random.Next(
                                        slimeColor.BlueRange.Minimum,
                                        slimeColor.BlueRange.Maximum
                                    )
                                )
                            );
                        }
                        else
                        {
                            greenSlime = new(
                                position,
                                slimeColor.SpecialColor
                            );

                            greenSlime.hasSpecialItem.Value = true;
                            greenSlime.objectsToDrop.Add("413");
                        }
                    }

                    greenSlime!.firstGeneration.Value = slime.As<bool>("FirstGeneration", patched: true);

                    if (slime.Has("Sex"))
                    {
                        greenSlime!.cute.Value = slime.As<Sex>("Sex", patched: true).Equals(Sex.Male);
                    }

                    indoors.addCharacter(greenSlime);
                }
            }
        }

        /// <summary>
        /// Picks a random tile to create a slime in a slime hutch.
        /// </summary>
        /// <returns>The location of the tile.</returns>
        private Vector2 PickRandomSlimeHutchTile() => _slimeHutchSafeTiles![Game1.random.Next(_slimeHutchSafeTiles.Count)];

        /// <summary>
        /// Constructs a basic building.
        /// </summary>
        /// <param name="basicBuilding">A <see cref="Data"/> object for the
        /// basic building.</param>
        /// <param name="buildingType">The game building type.</param>
        /// <returns>The constructed building if successful, or <c>null</c>
        /// otherwise.</returns>
        private Building? ConstructBasicBuilding(Data basicBuilding, string buildingType)
        {
            if (!GameLocation.buildStructure(
                buildingType,
                new(
                    basicBuilding.As<int>("At.X", patched: true),
                    basicBuilding.As<int>("At.Y", patched: true)
                ),
                Game1.player,
                out Building building,
                magicalConstruction: false,
                skipSafetyChecks: true
            ))
            {
                ContentPack.Warn(
                    I18n.Warning_Farm_CouldNotPlaceBuilding(
                        buildingType
                    )
                );

                return null;
            }

            building.FinishConstruction(onGameStart: true);

            return building;
        }

        /// <summary>
        /// Represents a slime color.
        /// </summary>
        private abstract class SlimeColor
        {
        }

        /// <summary>
        /// Represents a "don't-care" slime color that will be overridden by
        /// the game.
        /// </summary>
        private class NullSlimeColor : SlimeColor
        {
        }

        /// <summary>
        /// Represents a slime color based on a mine level.
        /// </summary>
        private class MineLevelSlimeColor : SlimeColor
        {
            private readonly int _mineLevel;

            /// <summary>
            /// The mine level.
            /// </summary>
            public int MineLevel => _mineLevel;

            /// <summary>
            /// Initializes a <see cref="MineLevelSlimeColor"/>.
            /// </summary>
            /// <param name="mineLevel"><inheritdoc cref="MineLevel"
            /// path="/summary"/></param>
            public MineLevelSlimeColor(int mineLevel)
            {
                _mineLevel = mineLevel;
            }
        }

        /// <summary>
        /// Represents a slime color based on a Color.
        /// </summary>
        private class ColorSlimeColor : SlimeColor
        {
            private readonly Color _color;

            /// <summary>
            /// The Color.
            /// </summary>
            public Color Color => _color;

            /// <summary>
            /// Initializes a <see cref="ColorSlimeColor"/>.
            /// </summary>
            /// <param name="color"><inheritdoc cref="Color"
            /// path="/summary"/></param>
            public ColorSlimeColor(Color color)
            {
                _color = color;
            }
        }

        /// <summary>
        /// Represents a slime color with a regular Color and a special Color.
        /// </summary>
        private class RegularColorAndSpecialColorSlimeColor : SlimeColor
        {
            private readonly Color _regularColor;
            private readonly Color _specialColor;

            /// <summary>
            /// The regular Color.
            /// </summary>
            public Color RegularColor => _regularColor;

            /// <summary>
            /// The special Color.
            /// </summary>
            public Color SpecialColor => _specialColor;

            /// <summary>
            /// Initializes a <see
            /// cref="RegularColorAndSpecialColorSlimeColor"/>.
            /// </summary>
            /// <param name="regularColor"><inheritdoc cref="RegularColor"
            /// path="/summary"/></param>
            /// <param name="specialColor"><inheritdoc cref="SpecialColor"
            /// path="/summary"/></param>
            public RegularColorAndSpecialColorSlimeColor(Color regularColor, Color specialColor)
            {
                _regularColor = regularColor;
                _specialColor = specialColor;
            }
        }

        /// <summary>
        /// Represents a slime color based on a Color randomly selected from a
        /// range of values.
        /// </summary>
        private class RangeSlimeColor : SlimeColor
        {
            private readonly int _minimum;
            private readonly int _maximum;

            /// <summary>
            /// The range minimum.
            /// </summary>
            public int Minimum => _minimum;

            /// <summary>
            /// The range maximum.
            /// </summary>
            public int Maximum => _maximum;

            /// <summary>
            /// Initializes a <see cref="RangeSlimeColor"/>.
            /// </summary>
            /// <param name="minimum"><inheritdoc cref="Minimum"
            /// path="/summary"/></param>
            /// <param name="maximum"><inheritdoc cref="Maximum"
            /// path="/summary"/></param>
            public RangeSlimeColor(int minimum, int maximum) : base()
            {
                _minimum = minimum;
                _maximum = maximum;
            }
        }

        /// <summary>
        /// Represents a slime color with a regular color based on a mine level
        /// and a special Color.
        /// </summary>
        private class MineLevelAndSpecialColorSlimeColor : SlimeColor
        {
            private readonly int _mineLevel;
            private readonly Color _specialColor;

            /// <summary>
            /// The mine level.
            /// </summary>
            public int MineLevel => _mineLevel;

            /// <summary>
            /// The special Color.
            /// </summary>
            public Color SpecialColor => _specialColor;

            /// <summary>
            /// Initializes a <see cref="MineLevelAndSpecialColorSlimeColor"/>.
            /// </summary>
            /// <param name="mineLevel"><inheritdoc cref="MineLevel"
            /// path="/summary"/></param>
            /// <param name="specialColor"><inheritdoc cref="SpecialColor"
            /// path="/summary"/></param>
            public MineLevelAndSpecialColorSlimeColor(int mineLevel, Color specialColor)
            {
                _mineLevel = mineLevel;
                _specialColor = specialColor;
            }
        }

        /// <summary>
        /// Represents a slime color based on a regular Color randomly selected
        /// from ranges of values and a special Color.
        /// </summary>
        private class RegularColorRangesAndSpecialColorSlimeColor : SlimeColor
        {
            private readonly RangeSlimeColor _redRange;
            private readonly RangeSlimeColor _greenRange;
            private readonly RangeSlimeColor _blueRange;
            private readonly Color _specialColor;

            /// <summary>
            /// The range of values to use to build the red component of a
            /// regular Color.
            /// </summary>
            public RangeSlimeColor RedRange => _redRange;

            /// <summary>
            /// The range of values to use to build the green component of a
            /// regular Color.
            /// </summary>
            public RangeSlimeColor GreenRange => _greenRange;

            /// <summary>
            /// The range of values to use to build the blue component of a
            /// regular Color.
            /// </summary>
            public RangeSlimeColor BlueRange => _blueRange;

            /// <summary>
            /// The special Color.
            /// </summary>
            public Color SpecialColor => _specialColor;

            /// <summary>
            /// Initializes a <see
            /// cref="RegularColorRangesAndSpecialColorSlimeColor"/>.
            /// </summary>
            /// <param name="redRange"><inheritdoc cref="RedRange"
            /// path="/summary"/></param>
            /// <param name="greenRange"><inheritdoc cref="GreenRange"
            /// path="/summary"/></param>
            /// <param name="blueRange"><inheritdoc cref="BlueRange"
            /// path="/summary"/></param>
            /// <param name="specialColor"><inheritdoc cref="SpecialColor"
            /// path="/summary"/></param>
            public RegularColorRangesAndSpecialColorSlimeColor(RangeSlimeColor redRange, RangeSlimeColor greenRange, RangeSlimeColor blueRange, Color specialColor)
            {
                _redRange = redRange;
                _greenRange = greenRange;
                _blueRange = blueRange;
                _specialColor = specialColor;
            }
        }
    }
}
