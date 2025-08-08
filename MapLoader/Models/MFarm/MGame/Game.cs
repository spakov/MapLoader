using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarm.MGame
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JGame.Game"/>
    /// </summary>
    internal class Game : Model
    {
        /// <summary>
        /// Initializes a <see cref="Game"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="gameSettings">The <see
        /// cref="JModels.JFarm.JGame.Game"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Game(ModelTree modelTree, JModels.JFarm.JGame.Game? gameSettings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "SpawnMonstersAtNight",
                gameSettings?.SpawnMonstersAtNight,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.spawn-monsters-at-night"
                }
            );
        }
    }
}
