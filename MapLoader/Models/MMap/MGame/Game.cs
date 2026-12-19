using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.Exceptions;
using System;
using System.IO;
using System.Linq;

namespace MapLoader.Models.MMap.MGame
{
    /// <summary>
    /// <inheritdoc
    /// cref="JModels.JMap.JGame.Game"/>
    /// </summary>
    internal class Game : Model
    {
        /// <summary>
        /// Initializes a <see cref="Game"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="gameSettings">The <see
        /// cref="JModels.JMap.JGame.Game"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Game(ModelTree modelTree, JModels.JMap.JGame.Game? gameSettings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<bool>(
                "SignDownArrow",
                gameSettings?.SignDownArrow,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.sign-down-arrow"
                },
                postInitValidator: (data, path) =>
                {
                    if (data.As<bool>(path))
                    {
                        if (!File.Exists(modelTree.ModelManager.ModAssets.Absolute(modelTree.ModelManager.ModAssets.DownArrow)))
                        {
                            throw new ModelAssetNotFoundException(
                                criticality,
                                path,
                                modelTree.ModelManager.ModAssets.DownArrow.Split('/').Last()
                            );
                        }
                    }
                }
            );
        }
    }
}
