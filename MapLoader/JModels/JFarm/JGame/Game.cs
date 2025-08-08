using MapLoader.JModels;

namespace MapLoader.JModels.JFarm.JGame
{
    /// <summary>
    /// Represents game-specific settings associated with the map.
    /// </summary>
    internal class Game : JModel
    {
        /// <summary>
        /// Whether to spawn monsters at night.
        /// </summary>
        public object? SpawnMonstersAtNight = null;
    }
}
