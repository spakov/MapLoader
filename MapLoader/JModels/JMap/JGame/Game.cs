using MapLoader.JModels;

namespace MapLoader.JModels.JMap.JGame
{
  /// <summary>
  /// Represents day-night tiles on the map.
  /// </summary>
  internal class Game : JModel {
    /// <summary>
    /// Whether to patch in the replacement of <c>_</c> with a down arrow in
    /// <c>LooseSprites/font_bold</c>.
    /// </summary>
    public object? SignDownArrow = null;
  }
}
