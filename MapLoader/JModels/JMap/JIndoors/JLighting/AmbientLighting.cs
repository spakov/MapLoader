using MapLoader.JModels.JCommon;

namespace MapLoader.JModels.JMap.JIndoors.JLighting
{
    /// <summary>
    /// Represents indoors ambient lighting configuration.
    /// </summary>
    internal class AmbientLighting : JModel
    {
        /// <summary>
        /// The RGB to subtract from white for daytime ambient lighting.
        /// </summary>
        public RGB? Daytime = null;

        /// <summary>
        /// The RGB to subtract from white for nighttime ambient lighting.
        /// </summary>
        public RGB? Nighttime = null;
    }
}
