using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.PlaceBuildings"/>
    /// </summary>
    internal class PlaceBuildings : Model
    {
        /// <summary>
        /// Initializes a <see cref="PlaceBuildings"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="placeBuildings">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.PlaceBuildings"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public PlaceBuildings(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.PlaceBuildings? placeBuildings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "SkipRaisingAnimalsQuest",
                placeBuildings?.SkipRaisingAnimalsQuest,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.skip-raising-animals-quest"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.Barn, Barn>(
                "Barns",
                placeBuildings?.Barns,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.barns"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.BigBarn, BigBarn>(
                "BigBarns",
                placeBuildings?.BigBarns,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.big-barns"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.DeluxeBarn, DeluxeBarn>(
                "DeluxeBarns",
                placeBuildings?.DeluxeBarns,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.deluxe-barns"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.Coop, Coop>(
                "Coops",
                placeBuildings?.Coops,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.coops"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.BigCoop, BigCoop>(
                "BigCoops",
                placeBuildings?.BigCoops,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.big-coops"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.DeluxeCoop, DeluxeCoop>(
                "DeluxeCoops",
                placeBuildings?.DeluxeCoops,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.deluxe-coops"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.FishPond, FishPond>(
                "FishPonds",
                placeBuildings?.FishPonds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.fish-ponds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "Mills",
                placeBuildings?.Mills,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.mills"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "Sheds",
                placeBuildings?.Sheds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.sheds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "BigSheds",
                placeBuildings?.BigSheds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.big-sheds"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "Silos",
                placeBuildings?.Silos,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.silos"
                }
            );

            AddList<JModels.JFarm.JPlaceBuildings.SlimeHutch, SlimeHutch>(
                "SlimeHutches",
                placeBuildings?.SlimeHutches,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.slime-hutches"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "Stable",
                placeBuildings?.Stable,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.stable"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "Wells",
                placeBuildings?.Wells,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.wells"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "EarthObelisk",
                placeBuildings?.EarthObelisk,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.earth-obelisk"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "WaterObelisk",
                placeBuildings?.WaterObelisk,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.water-obelisk"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "DesertObelisk",
                placeBuildings?.DesertObelisk,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.desert-obelisk"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "IslandObelisk",
                placeBuildings?.IslandObelisk,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.island-obelisk"
                }
            );

            AddList<JModels.JCommon.Location, Location>(
                "JunimoHuts",
                placeBuildings?.JunimoHuts,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.junimo-huts"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "GoldClock",
                placeBuildings?.GoldClock,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.gold-clock"
                }
            );
        }
    }
}
