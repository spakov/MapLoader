using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models.MCommon;
using System;

namespace MapLoader.Models.MFarm.MEntryPoints
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.JEntryPoints.EntryPoints"/>
    /// </summary>
    internal class EntryPoints : Model
    {
        /// <summary>
        /// Initializes an <see cref="EntryPoints"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="Model.Model"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="entryPoints">The <see
        /// cref="JModels.JFarm.JEntryPoints.EntryPoints"/> used to
        /// populate this Model with data.</param>
        /// <param name="schema"><inheritdoc cref="Model.Model"
        /// path="/param[@name='schema']"/></param>
        /// <param name="criticality"><inheritdoc cref="Model.Model"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc cref="Model.Model"
        /// path="/param[@name='postInitValidator']"/></param>
        public EntryPoints(ModelTree modelTree, JModels.JFarm.JEntryPoints.EntryPoints? entryPoints, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator) : base(modelTree, schema, criticality, postInitValidator)
        {
            AddModel<JModels.JCommon.Location, Location>(
                "Backwoods",
                entryPoints?.Backwoods,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.backwoods"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "BusStop",
                entryPoints?.BusStop,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.bus-stop"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "FarmCave",
                entryPoints?.FarmCave,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.farm-cave"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "Forest",
                entryPoints?.Forest,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.forest"
                }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "WarpTotem",
                entryPoints?.WarpTotem,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.warp-totem"
                }
            );
        }
    }
}
