using MapLoader.JModels.JMap.JOutdoors.JArtifactSpots;
using MapLoader.JModels.JMap.JOutdoors.JBasics;
using MapLoader.JModels.JMap.JOutdoors.JDailyStumps;
using MapLoader.JModels.JMap.JOutdoors.JDebris;
using MapLoader.JModels.JMap.JOutdoors.JFishingAreas;
using MapLoader.JModels.JMap.JOutdoors.JForage;
using MapLoader.JModels.JMap.JOutdoors.JGrass;
using MapLoader.JModels.JMap.JOutdoors.JOutdoorSounds;
using MapLoader.JModels.JMap.JOutdoors.JPlaceFences;
using MapLoader.JModels.JMap.JOutdoors.JQuarry;
using MapLoader.JModels.JMap.JOutdoors.JTrees;
using MapLoader.JModels.JMap.JOutdoors.JWeeds;
using System.Collections.Generic;

namespace MapLoader.JModels.JMap.JOutdoors
{
    /// <summary>
    /// Represents an outdoors location.
    /// </summary>
    internal class Outdoors : JModel
    {
        /// <summary>
        /// Artifact spots settings for the map.
        /// </summary>
        public ArtifactSpots? ArtifactSpots = null;

        /// <summary>
        /// Basic outdoors location configuration.
        /// </summary>
        public Basics? Basics = null;

        /// <summary>
        /// Daily stump spawn locations.
        /// </summary>
        public DailyStumps? DailyStumps = null;

        /// <summary>
        /// Debris settings for the map.
        /// </summary>
        public Debris? Debris = null;

        /// <summary>
        /// Fishing settings.
        /// </summary>
        public FishingAreas? FishingAreas = null;

        /// <summary>
        /// Forage settings.
        /// </summary>
        public Forage? Forage = null;

        /// <summary>
        /// Grass spread configuration.
        /// </summary>
        public Grass? Grass = null;

        /// <summary>
        /// Outdoor sounds configuration.
        /// </summary>
        public OutdoorSounds? OutdoorSounds = null;

        /// <summary>
        /// Fences placed on the map.
        /// </summary>
        public List<PlaceFence>? PlaceFences = null;

        /// <summary>
        /// Map quarry configuration.
        /// </summary>
        public Quarry? Quarry = null;

        /// <summary>
        /// Map trees configuration.
        /// </summary>
        public Trees? Trees = null;

        /// <summary>
        /// Weed spawn properties.
        /// </summary>
        public Weeds? Weeds = null;
    }
}
