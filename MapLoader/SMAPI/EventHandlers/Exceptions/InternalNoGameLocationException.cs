using MapLoader.Exceptions;
using StardewValley;

namespace MapLoader.SMAPI.EventHandlers.Exceptions
{
    /// <summary>
    /// Represents inability to find a game location in
    /// <see cref="Game1.locations"/>.
    /// </summary>
    /// <remarks><inheritdoc cref="InternalException"
    /// path="/remarks"/></remarks>
    class InternalNoGameLocationException : InternalException
    {
        /// <summary>
        /// Initializes an <see cref="InternalNoGameLocationException"/>.
        /// </summary>
        /// <param name="criticality"><inheritdoc
        /// cref="InternalException.InternalException"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="gameLocationKey">The <see
        /// cref="ChildEventHandler.GameLocationKey"/> that did not
        /// exist.</param>
        public InternalNoGameLocationException(Criticality criticality, string gameLocationKey) : base(criticality, I18n.Error_Map_NoGameLocation(gameLocationKey))
        {
        }
    }
}
