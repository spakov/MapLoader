using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MMap.MOutdoors.MArtifactSpots;
using MapLoader.Models.MMap.MOutdoors.MBasics;
using MapLoader.Models.MMap.MOutdoors.MDailyStumps;
using MapLoader.Models.MMap.MOutdoors.MDebris;
using MapLoader.Models.MMap.MOutdoors.MFishingAreas;
using MapLoader.Models.MMap.MOutdoors.MForage;
using MapLoader.Models.MMap.MOutdoors.MGrass;
using MapLoader.Models.MMap.MOutdoors.MOutdoorSounds;
using MapLoader.Models.MMap.MOutdoors.MPlaceFences;
using MapLoader.Models.MMap.MOutdoors.MQuarry;
using MapLoader.Models.MMap.MOutdoors.MTrees;
using MapLoader.Models.MMap.MOutdoors.MWeeds;
using System;

namespace MapLoader.Models.MMap.MOutdoors
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.Outdoors"/>
    /// </summary>
    /// <seealso cref="JModels.JMap.JIndoors.Indoors"/>
    internal class Outdoors : Model
    {
        /// <summary>
        /// Initializes an <see cref="Outdoors"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="outdoors">The <see
        /// cref="JModels.JMap.JOutdoors.Outdoors"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Outdoors(ModelTree modelTree, JModels.JMap.JOutdoors.Outdoors? outdoors, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JMap.JOutdoors.JArtifactSpots.ArtifactSpots, ArtifactSpots>(
                "ArtifactSpots",
                outdoors?.ArtifactSpots,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.artifact-spots"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JBasics.Basics, Basics>(
                "Basics",
                outdoors?.Basics,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.basics"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JDailyStumps.DailyStumps, DailyStumps>(
                "DailyStumps",
                outdoors?.DailyStumps,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.daily-stumps"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JDebris.Debris, Debris>(
                "Debris",
                outdoors?.Debris,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.debris"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JFishingAreas.FishingAreas, FishingAreas>(
                "FishingAreas",
                outdoors?.FishingAreas,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.fishing-areas"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JForage.Forage, Forage>(
                "Forage",
                outdoors?.Forage,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.forage"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JGrass.Grass, Grass>(
                "Grass",
                outdoors?.Grass,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.grass"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JOutdoorSounds.OutdoorSounds, OutdoorSounds>(
                "OutdoorSounds",
                outdoors?.OutdoorSounds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.outdoor-sounds"
                }
            );

            AddList<JModels.JMap.JOutdoors.JPlaceFences.PlaceFence, PlaceFence>(
                "PlaceFences",
                outdoors?.PlaceFences,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.place-fences"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JQuarry.Quarry, Quarry>(
                "Quarry",
                outdoors?.Quarry,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.quarry"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JTrees.Trees, Trees>(
                "Trees",
                outdoors?.Trees,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.trees"
                }
            );

            AddModel<JModels.JMap.JOutdoors.JWeeds.Weeds, Weeds>(
                "Weeds",
                outdoors?.Weeds,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.weeds"
                }
            );
        }
    }
}
