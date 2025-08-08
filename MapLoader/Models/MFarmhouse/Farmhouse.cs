using MapLoader.Exceptions;
using MapLoader.Models.MFarmhouse.MDecor;
using MapLoader.Models.MFarmhouse.MGift;
using MapLoader.Models.MFarmhouse.MPlaceFurniture;

namespace MapLoader.Models.MFarmhouse
{
    /// <summary>
    /// <inheritdoc cref="JModels.JFarmhouse.Farmhouse"/>
    /// </summary>
    internal class Farmhouse : RootModel<JModels.JFarmhouse.Farmhouse>
    {
        /// <summary>
        /// The <see cref="StardewModdingAPI.ITranslationHelper"/> JSON key
        /// associated with <see cref="Farmhouse"/>.
        /// </summary>
        public static string DocKey => "farmhouse";

        /// <summary>
        /// The <see cref="DataHelper.Data"/> path key associated with
        /// <see cref="Farmhouse"/>.
        /// </summary>
        public static string Key => "Farmhouse";

        /// <inheritdoc/>
        public Farmhouse(ModelTree modelTree, Schema schema, Criticality criticality, string? file) : base(modelTree, schema, criticality, file)
        {
        }

        /// <inheritdoc/>
        /// <param name="farmhouse"><inheritdoc
        /// path="/param[@name='jModel']"/></param>
        /// <param name="schema"><inheritdoc
        /// path="/param[@name='schema']"/></param>
        protected override void Add(JModels.JFarmhouse.Farmhouse? farmhouse, Schema schema)
        {
            AddField<bool>(
                "UseMapMusic",
                farmhouse?.UseMapMusic,
                new()
                {
                    IsRequired = false,
                    DefaultValue = false,
                    DocKey = $"{schema.DocKey}.use-map-music"
                }
            );

            AddModel<JModels.JFarmhouse.JDecor.Decor, Decor>(
                "Decor",
                farmhouse?.Decor,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.decor"
                }
            );

            AddModel<JModels.JFarmhouse.JGift.Gift, Gift>(
                "Gift",
                farmhouse?.Gift,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.gift"
                }
            );

            AddModel<JModels.JFarmhouse.JPlaceFurniture.PlaceFurniture, PlaceFurniture>(
                "PlaceFurniture",
                farmhouse?.PlaceFurniture,
                new()
                {
                    IsRequired = false,
                    DocKey = $"{schema.DocKey}.place-furniture"
                }
            );
        }
    }
}
