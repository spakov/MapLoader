using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Models.Exceptions;
using MapLoader.Models.MFarm.MBuildings;
using MapLoader.Models.MFarm.MEntryPoints;
using MapLoader.Models.MFarm.MForage;
using MapLoader.Models.MFarm.MGame;
using MapLoader.Models.MFarm.MPlaceBuildings;
using System.IO;
using System.Linq;

namespace MapLoader.Models.MFarm
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarm.Farm"/>
    /// </summary>
    internal class Farm : RootModel<JModels.JFarm.Farm>
    {
        /// <summary>
        /// The <see cref="StardewModdingAPI.ITranslationHelper"/> JSON key
        /// associated with <see cref="Farm"/>.
        /// </summary>
        public static string DocKey => "farm";

        /// <summary>
        /// The <see cref="DataHelper.Data"/> path key associated with
        /// <see cref="Farm"/>.
        /// </summary>
        public static string Key => "Farm";

        /// <inheritdoc/>
        public Farm(ModelTree modelTree, Schema schema, Criticality criticality, string file) : base(modelTree, schema, criticality, file)
        {
        }

        /// <inheritdoc/>
        /// <param name="farm"><inheritdoc
        /// path="/param[@name='jModel']"/></param>
        /// <param name="schema"><inheritdoc
        /// path="/param[@name='schema']"/></param>
        protected override void Add(JModels.JFarm.Farm? farm, Schema schema)
        {
            AddField<string>(
                "Name",
                farm?.Name,
                new()
                {
                    IsRequired = true,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.FarmType,
                    DocKey = $"{schema.DocKey}.name"
                }
            );

            AddField<string>(
                "Description",
                farm?.Description,
                new()
                {
                    IsRequired = true,
                    IllegalCharacters = Fields.Schema.IllegalCharacterPrototypes.FarmType,
                    DocKey = $"{schema.DocKey}.description"
                }
            );

            AddField<string>(
                "Icon",
                farm?.Icon,
                new()
                {
                    IsRequired = false,
                    DefaultValue = new NullDefaultValue(),
                    IsFile = true,
                    DocKey = $"{schema.DocKey}.icon"
                },
                postInitValidator: (data, path) =>
                {
                    if (!data.Has(path))
                    {
                        if (!File.Exists(ModelTree.ModelManager.ModAssets.Absolute(ModelTree.ModelManager.ModAssets.Icon)))
                        {
                            throw new ModelAssetNotFoundException(
                                Criticality.FarmBreaking,
                                path,
                                ModelTree.ModelManager.ModAssets.Icon.Split('/').Last()
                            );
                        }
                    }
                }
            );

            AddField<string>(
                "WorldMap",
                farm?.WorldMap,
                new()
                {
                    IsRequired = false,
                    DefaultValue = new NullDefaultValue(),
                    IsFile = true,
                    DocKey = $"{schema.DocKey}.world-map"
                },
                postInitValidator: (data, path) =>
                {
                    if (!data.Has(path))
                    {
                        if (!File.Exists(ModelTree.ModelManager.ModAssets.Absolute(ModelTree.ModelManager.ModAssets.WorldMap)))
                        {
                            throw new ModelAssetNotFoundException(
                                Criticality.FarmBreaking,
                                path,
                                ModelTree.ModelManager.ModAssets.WorldMap.Split('/').Last()
                            );
                        }
                    }
                }
            );

            AddModel<JModels.JFarm.JBuildings.Buildings, Buildings>(
                "Buildings",
                farm?.Buildings,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.buildings"
                }
            );

            AddModel<JModels.JFarm.JEntryPoints.EntryPoints, EntryPoints>(
                "EntryPoints",
                farm?.EntryPoints,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.entry-points"
                }
            );

            AddModel<JModels.JFarm.JForage.Forage, Forage>(
                "Forage",
                farm?.Forage,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.forage"
                }
            );

            AddModel<JModels.JFarm.JGame.Game, Game>(
                "Game",
                farm?.Game,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.game"
                }
            );

            AddModel<JModels.JFarm.JPlaceBuildings.PlaceBuildings, PlaceBuildings>(
                "PlaceBuildings",
                farm?.PlaceBuildings,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.place-buildings"
                }
            );
        }
    }
}
