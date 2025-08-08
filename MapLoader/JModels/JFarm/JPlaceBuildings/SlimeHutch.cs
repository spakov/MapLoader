using System.Collections.Generic;

namespace MapLoader.JModels.JFarm.JPlaceBuildings
{
    /// <summary>
    /// Represents a slime hutch to place on the farm.
    /// </summary>
    internal class SlimeHutch : AnimalBuilding
    {
        /// <summary>
        /// Whether to skip the Marlon visit event.
        /// </summary>
        public object? SkipEvent = null;

        /// <summary>
        /// A list of black slimes to place in the hutch.
        /// </summary>
        public List<Slime>? BlackSlimes = null;

        /// <summary>
        /// A list of blue slimes to place in the hutch.
        /// </summary>
        public List<Slime>? BlueSlimes = null;

        /// <summary>
        /// A list of copper slimes to place in the hutch.
        /// </summary>
        public List<Slime>? CopperSlimes = null;

        /// <summary>
        /// A list of diamond slimes to place in the hutch.
        /// </summary>
        public List<Slime>? DiamondSlimes = null;

        /// <summary>
        /// A list of gold slimes to place in the hutch.
        /// </summary>
        public List<Slime>? GoldSlimes = null;

        /// <summary>
        /// A list of green slimes to place in the hutch.
        /// </summary>
        public List<Slime>? GreenSlimes = null;

        /// <summary>
        /// A list of iron slimes to place in the hutch.
        /// </summary>
        public List<Slime>? IronSlimes = null;

        /// <summary>
        /// A list of prismatic slimes to place in the hutch.
        /// </summary>
        public List<Slime>? PrismaticSlimes = null;

        /// <summary>
        /// A list of purple slimes to place in the hutch.
        /// </summary>
        public List<Slime>? PurpleSlimes = null;

        /// <summary>
        /// A list of red slimes to place in the hutch.
        /// </summary>
        public List<Slime>? RedSlimes = null;

        /// <summary>
        /// A list of sea slimes to place in the hutch.
        /// </summary>
        public List<Slime>? SeaSlimes = null;

        /// <summary>
        /// A list of tiger slimes to place in the hutch.
        /// </summary>
        public List<Slime>? TigerSlimes = null;

        /// <summary>
        /// A list of yellow slimes to place in the hutch.
        /// </summary>
        public List<Slime>? YellowSlimes = null;
    }
}
