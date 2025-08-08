using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MFishingAreas
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JFishingAreas.FishingAreas"/>
    /// </summary>
    internal class FishingAreas : Model
    {
        /// <summary>
        /// Initializes a <see cref="FishingAreas"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="fishingAreas">The <see
        /// cref="JModels.JMap.JOutdoors.JFishingAreas.FishingAreas"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public FishingAreas(ModelTree modelTree, JModels.JMap.JOutdoors.JFishingAreas.FishingAreas? fishingAreas, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<FishingAreaType>(
                "DefaultType",
                fishingAreas?.DefaultType,
                new()
                {
                    IsRequired = true,
                    ValidChoices = typeof(FishingAreaType),
                    DocKey = $"{schema.DocKey}.default-type"
                }
            );

            AddField<int>(
                "CrabPotJunkChance",
                fishingAreas?.CrabPotJunkChance,
                new()
                {
                    IsRequired = false,
                    DefaultValue = 20,
                    MinimumValue = 0,
                    MaximumValue = 100,
                    DocKey = $"{schema.DocKey}.crab-pot-junk-chance"
                }
            );

            AddField<bool>(
                "MakeOceanTropical",
                fishingAreas?.MakeOceanTropical,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.make-ocean-tropical"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "DesertFish",
                fishingAreas?.DesertFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.desert-fish"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "LakeFish",
                fishingAreas?.LakeFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.lake-fish"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "OceanFish",
                fishingAreas?.OceanFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.ocean-fish"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "PondFish",
                fishingAreas?.PondFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.pond-fish"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "RiverFish",
                fishingAreas?.RiverFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.river-fish"
                }
            );

            AddList<JModels.JCommon.Rectangle, Rectangle>(
                "TropicalFish",
                fishingAreas?.TropicalFish,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.tropical-fish"
                }
            );
        }
    }
}
