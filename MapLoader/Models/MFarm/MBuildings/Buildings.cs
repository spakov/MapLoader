using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MFarm.MBuildings
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JBuildings.Buildings"/>
    /// </summary>
    internal class Buildings : Model
    {
        /// <summary>
        /// Initializes a <see cref="Buildings"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="buildings">The <see
        /// cref="JModels.JFarm.JBuildings.Buildings"/> used to populate
        /// this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public Buildings(ModelTree modelTree, JModels.JFarm.JBuildings.Buildings? buildings, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "Farmhouse",
                buildings?.Farmhouse,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.farmhouse"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "GrandpaShrine",
                buildings?.GrandpaShrine,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.grandpa-shrine"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "Greenhouse",
                buildings?.Greenhouse,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.greenhouse"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "PetBowl",
                buildings?.PetBowl,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.pet-bowl"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "ShippingBin",
                buildings?.ShippingBin,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.shipping-bin"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "SpouseArea",
                buildings?.SpouseArea,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.spouse-area"
                }
            );
        }
    }
}
