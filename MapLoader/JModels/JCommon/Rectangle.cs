using MapLoader.JModels;

namespace MapLoader.JModels.JCommon
{
  /// <summary>
  /// Represents a rectangle, which is a <see cref="Location"/> and an
  /// optional height and width.
  /// </summary>
  /// <remarks>Used by many <see cref="JModel"/>s.</remarks>
  internal class Rectangle : JModel {
    /// <summary>
    /// The top-left corner of the Rectangle.
    /// </summary>
    public Location? At = null;

    /// <summary>
    /// The width of the Rectangle.
    /// </summary>
    public object? Width = null;

    /// <summary>
    /// The height of the Rectangle.
    /// </summary>
    public object? Height = null;
  }
}
