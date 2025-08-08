using MapLoader.JModels;

namespace MapLoader.JModels.JCommon
{
    /// <summary>
    /// Represents red, green, and blue values.
    /// </summary>
    /// <remarks>Used by many <see cref="JModel"/>s.</remarks>
    internal class RGB : JModel
    {
        /// <summary>
        /// The red value of the RGB.
        /// </summary>
        public object? Red = null;

        /// <summary>
        /// The green value of the RGB.
        /// </summary>
        public object? Green = null;

        /// <summary>
        /// The blue value of the RGB.
        /// </summary>
        public object? Blue = null;
    }
}
