using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MMap.MOutdoors.MQuarry
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.JOutdoors.JQuarry.Quarry"/>
    /// </summary>
    internal class Quarry : Model
    {
        /// <summary>
        /// Initializes a <see cref="Quarry"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="quarry">The <see
        /// cref="JModels.JMap.JOutdoors.JQuarry.Quarry"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Quarry(ModelTree modelTree, JModels.JMap.JOutdoors.JQuarry.Quarry? quarry, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Rectangle, Rectangle>(
              "Area",
              quarry?.Area,
              new()
              {
                  IsRequired = true,
                  DocKey = $"{schema.DocKey}.area"
              }
            );
        }
    }
}
