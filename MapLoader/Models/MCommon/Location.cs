using MapLoader.DataHelper;
using MapLoader.Exceptions;
using System;

namespace MapLoader.Models.MCommon
{
    /// <summary>
    /// <inheritdoc cref="JModels.JCommon.Location"/>
    /// </summary>
    internal class Location : Model
    {
        /// <summary>
        /// Initializes a <see cref="Location"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="location">The <see
        /// cref="JModels.JCommon.Location"/> used to populate this
        /// Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Location(ModelTree modelTree, JModels.JCommon.Location? location, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddField<int>(
                "X",
                location?.X,
                new()
                {
                    IsRequired = true,
                    DocKey = "location.x"
                }
            );

            AddField<int>(
                "Y",
                location?.Y,
                new()
                {
                    IsRequired = true,
                    DocKey = "location.y"
                }
            );
        }
    }
}
