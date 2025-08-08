using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Fields.Enums;
using System;

namespace MapLoader.Models.MFarm.MPlaceBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JPlaceBuildings.Slime"/>
    /// </summary>
    internal class Slime : Model
    {
        /// <summary>
        /// Initializes a <see cref="Slime"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="slime">The <see
        /// cref="JModels.JFarm.JPlaceBuildings.Slime"/>
        /// used to populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Slime(ModelTree modelTree, JModels.JFarm.JPlaceBuildings.Slime? slime, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<Sex>(
                "Sex",
                slime?.Sex,
                new()
                {
                    IsRequired = false,
                    DefaultValue = new NullDefaultValue(),
                    ValidChoices = typeof(Sex),
                    DocKey = "slime.sex"
                }
            );

            AddField<bool>(
                "FirstGeneration",
                slime?.FirstGeneration,
                new()
                {
                    IsRequired = false,
                    DefaultValue = true,
                    DocKey = "slime.first-generation"
                }
            );

            AddField<bool>(
                "ForceSpecial",
                slime?.ForceSpecial,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = "slime.force-special"
                }
            );
        }
    }
}
