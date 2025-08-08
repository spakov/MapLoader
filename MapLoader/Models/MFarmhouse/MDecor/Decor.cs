using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MFarmhouse.MDecor
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarmhouse.JDecor.Decor"/>
    /// </summary>
    internal class Decor : Model
    {
        /// <summary>
        /// Initializes a <see cref="Decor"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="decor">The <see
        /// cref="JModels.JFarmhouse.JDecor.Decor"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Decor(ModelTree modelTree, JModels.JFarmhouse.JDecor.Decor? decor, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<string>(
                "Flooring",
                decor?.Flooring,
                new()
                {
                    IsRequired = false,
                    DefaultValue = "0",
                    ItemType = Fields.ItemType.Flooring,
                    DocKey = $"{schema.DocKey}.flooring"
                }
            );

            AddField<string>(
                "Wallpaper",
                decor?.Wallpaper,
                new()
                {
                    IsRequired = false,
                    DefaultValue = "0",
                    ItemType = Fields.ItemType.Wallpaper,
                    DocKey = $"{schema.DocKey}.wallpaper"
                }
            );
        }
    }
}
