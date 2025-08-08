using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;
using System.Collections.Generic;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.SlimeHutch"/>
    /// </summary>
    /// <seealso cref="JModels.JFarm.JPlaceBuildings.SlimeHutch"/>
    internal class SlimeHutch : AnimalBuilding
    {
        /// <summary>
        /// Initializes a <see cref="SlimeHutch"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="slimeHutch">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.SlimeHutch"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public SlimeHutch(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.SlimeHutch? slimeHutch, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, slimeHutch, schema, criticality, postInitValidator)
        {
            capacity = 20;

            animalTypes.AddRange(
                new List<string>()
                {
                    "BlackSlimes",
                    "BlueSlimes",
                    "CopperSlimes",
                    "DiamondSlimes",
                    "GoldSlimes",
                    "GreenSlimes",
                    "IronSlimes",
                    "PrismaticSlimes",
                    "PurpleSlimes",
                    "RedSlimes",
                    "SeaSlimes",
                    "TigerSlimes",
                    "YellowSlimes"
                }
            );

            AddField<bool>(
                "SkipEvent",
                slimeHutch?.SkipEvent,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.skip-event"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "BlackSlimes",
                slimeHutch?.BlackSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.black-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "BlueSlimes",
                slimeHutch?.BlueSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.blue-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "CopperSlimes",
                slimeHutch?.CopperSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.copper-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "DiamondSlimes",
                slimeHutch?.DiamondSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.diamond-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "GoldSlimes",
                slimeHutch?.GoldSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.gold-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "GreenSlimes",
                slimeHutch?.GreenSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.green-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "IronSlimes",
                slimeHutch?.CopperSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.iron-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "PrismaticSlimes",
                slimeHutch?.PrismaticSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.prismatic-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "PurpleSlimes",
                slimeHutch?.PurpleSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.purple-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "RedSlimes",
                slimeHutch?.RedSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.red-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "SeaSlimes",
                slimeHutch?.SeaSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.sea-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "TigerSlimes",
                slimeHutch?.TigerSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.tiger-slimes"
                },
                AnimalCountValidator
            );

            AddList<JModels.JFarm.JPlaceBuildings.Slime, Slime>(
                "YellowSlimes",
                slimeHutch?.YellowSlimes,
                new()
                {
                    IsRequired = false,
                    DocKey = "slime.yellow-slimes"
                },
                AnimalCountValidator
            );
        }
    }
}
