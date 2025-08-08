using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Models.Exceptions;
using MapLoader.Models.MCommon;
using MapLoader.Models.MMap.MGame;
using MapLoader.Models.MMap.MGroundItems;
using MapLoader.Models.MMap.MIndoors;
using MapLoader.Models.MMap.MLamps;
using MapLoader.Models.MMap.MLogic;
using MapLoader.Models.MMap.MMapString;
using MapLoader.Models.MMap.MMusic;
using MapLoader.Models.MMap.MOutdoors;
using MapLoader.Models.MMap.MOverrides;
using MapLoader.Models.MMap.MWarps;

namespace MapLoader.Models.MMap
{
    /// <summary>
    /// <inheritdoc cref="JModels.JMap.Map"/>
    /// </summary>
    internal class Map : RootModel<JModels.JMap.Map>
    {
        /// <summary>
        /// The <see cref="StardewModdingAPI.ITranslationHelper"/> JSON key
        /// associated with <see cref="Map"/>.
        /// </summary>
        public static string DocKey => "map";

        /// <summary>
        /// The <see cref="DataHelper.Data"/> path key associated with
        /// <see cref="Map"/>.
        /// </summary>
        public static string Key => "Map";

        /// <inheritdoc/>
        public Map(ModelTree modelTree, Schema schema, Criticality criticality, string? file) : base(modelTree, schema, criticality, file)
        {
        }

        /// <inheritdoc/>
        /// <param name="map"><inheritdoc
        /// path="/param[@name='jModel']"/></param>
        /// <param name="schema"><inheritdoc
        /// path="/param[@name='schema']"/></param>
        protected override void Add(JModels.JMap.Map? map, Schema schema)
        {
            AddField<string>(
                "Name",
                map?.Name,
                new()
                {
                    IsRequired = false,
                    DefaultValue = new NullDefaultValue(),
                    DocKey = $"{schema.DocKey}.name"
                },
                postInitValidator: (data, path) =>
                {
                    string farmPath = ".Farm";

                    if (data.Has(path) && data.Has(farmPath))
                    {
                        throw new ModelUselessFieldException(
                            Criticality.NonBreaking,
                            path,
                            farmPath
                        );
                    }

                    if (!data.Has(path) && !data.Has(farmPath))
                    {
                        throw new ModelException(
                            Criticality.MapBreaking,
                            I18n.Error_Field_Template_Null_Variant(
                            path,
                            I18n.Error_Field_ValueIsRequired()
                            )
                        );
                    }
                }
            );

            AddField<string>(
                  "MapFile",
                  map?.MapFile,
                  new()
                  {
                      IsRequired = true,
                      IsFile = true,
                      DocKey = $"{schema.DocKey}.map-file"
                  }
            );

            AddModel<JModels.JCommon.Location, Location>(
                "DefaultEntryPoint",
                map?.DefaultEntryPoint,
                new()
                {
                    IsRequired = true,
                    DocKey = $"{schema.DocKey}.default-entry-point"
                }
            );

            AddModel<JModels.JMap.JGame.Game, Game>(
                "Game",
                map?.Game,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.game"
                }
            );

            AddList<JModels.JMap.JGroundItems.GroundItem, GroundItem>(
                "GroundItems",
                map?.GroundItems,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.ground-items"
                }
            );

            AddModel<JModels.JMap.JIndoors.Indoors, Indoors>(
                "Indoors",
                map?.Indoors,
                new()
                {
                    IsRequired = false,
                    MutexKey = "IndoorsOutdoors",
                    DocKey = $"{schema.DocKey}.indoors"
                }
            );

            AddModel<JModels.JMap.JLamps.Lamps, Lamps>(
                "Lamps",
                map?.Lamps,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.lamps"
                }
            );

            AddModel<JModels.JMap.JLogic.Logic, Logic>(
                "Logic",
                map?.Logic,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.logic"
                }
            );

            AddModel<JModels.JMap.JMusic.Music, Music>(
                "Music",
                map?.Music,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.music"
                }
            );

            AddModel<JModels.JMap.JOutdoors.Outdoors, Outdoors>(
                "Outdoors",
                map?.Outdoors,
                new()
                {
                    IsRequired = false,
                    MutexKey = "IndoorsOutdoors",
                    DocKey = $"{schema.DocKey}.outdoors"
                }
            );

            AddModel<JModels.JMap.JOverrides.Overrides, Overrides>(
                "Overrides",
                map?.Overrides,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.overrides"
                }
            );

            AddList<JModels.JMap.JMapString.MapString, MapString>(
                "Strings",
                map?.Strings,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.map-strings"
                }
            );

            AddModel<JModels.JMap.JWarps.Warps, Warps>(
                "Warps",
                map?.Warps,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.warps"
                }
            );
        }
    }
}
