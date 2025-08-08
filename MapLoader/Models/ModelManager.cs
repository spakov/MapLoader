using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.JModels;
using MapLoader.JsonUtil;
using MapLoader.Models.Exceptions;
using MapLoader.Models.MFarm;
using MapLoader.Models.MFarmhouse;
using MapLoader.Models.MMap;
using MapLoader.SMAPI.ContentPacks;
using System.Collections.Generic;

namespace MapLoader.Models
{
    /// <summary>
    /// Manages initialization of <see cref="Model"/> objects for a <see
    /// cref="Models.ModelTree"/>.
    /// </summary>
    internal class ModelManager
    {
        private readonly ContentPackManager _contentPackManager;
        private readonly ContentPack? _contentPack;
        private readonly ModelTree _modelTree;
        private readonly Data _data;

        /// <summary>
        /// The root <see cref="DataHelper.Data"/> object.
        /// </summary>
        public Data Data => _data;

        /// <summary>
        /// A list of <see cref="ModelException"/>s, used to present to the
        /// user after initialization.
        /// </summary>
        public List<ModelException> Errors => _modelTree.Errors;

        /// <inheritdoc cref="ContentPackManager.ModAssets"/>
        public ModAssets ModAssets => _contentPackManager.ModAssets;

        /// <summary>
        /// The root <see cref="Models.ModelTree"/>.
        /// </summary>
        public ModelTree ModelTree => _modelTree;

        /// <inheritdoc cref="ContentPack.Payload"/>
        public Payload? ContentPackPayload => _contentPack?.Payload;

        /// <inheritdoc cref="ContentPackManager.DocKey"/>
        public string DocKey(string key) => _contentPackManager.DocKey(key);

        /// <inheritdoc cref="Json.Deserialize{T}(string, Criticality)"/>
        public static T DeserializeJson<T>(string file, Criticality criticality) where T : JModel => Json.Deserialize<T>(file, criticality);

        /// <inheritdoc cref="ContentPackManager.Debug"/>
        public void Debug(string message) => _contentPackManager.Debug(message);

        /// <inheritdoc cref="ContentPackManager.Warn"/>
        public void Warn(string message) => _contentPackManager.Warn(message);

        /// <summary>
        /// Initializes a prototype <see cref="ModelManager"/>.
        /// </summary>
        /// <param name="contentPackManager">The mod's <see
        /// cref="ContentPackManager"/>.</param>
        public ModelManager(ContentPackManager contentPackManager)
        {
            _contentPackManager = contentPackManager;

            _modelTree = new(this);

            _modelTree.AddRootModel<JModels.JMap.Map, Map>(
                Map.Key,
                Map.DocKey
            );

            _modelTree.AddRootModel<JModels.JFarm.Farm, Farm>(
                Farm.Key,
                Farm.DocKey
            );

            _modelTree.AddRootModel<JModels.JFarmhouse.Farmhouse, Farmhouse>(
                Farmhouse.Key,
                Farmhouse.DocKey
            );

            _data = new(_modelTree);
        }

        /// <summary>
        /// Initializes a non-prototype <see cref="ModelManager"/>.
        /// </summary>
        public ModelManager(ContentPackManager contentPackManager, ContentPack contentPack)
        {
            _contentPackManager = contentPackManager;
            _contentPack = contentPack;

            _modelTree = new(this);

            if (contentPack.Payload.Map is not null)
            {
                try
                {
                    _modelTree.AddRootModel<JModels.JMap.Map, Map>(
                        Map.Key,
                        Map.DocKey,
                        Criticality.MapBreaking,
                        contentPack.Payload.Map
                    );
                }
                catch (ModelException e)
                {
                    _modelTree.AddError(e);
                }
            }

            if (contentPack.Payload.Farm is not null)
            {
                try
                {
                    _modelTree.AddRootModel<JModels.JFarm.Farm, Farm>(
                        Farm.Key,
                        Farm.DocKey,
                        Criticality.FarmBreaking,
                        contentPack.Payload.Farm
                    );
                }
                catch (ModelException e)
                {
                    _modelTree.AddError(e);
                }
            }

            if (contentPack.Payload.Farmhouse is not null)
            {
                try
                {
                    _modelTree.AddRootModel<JModels.JFarmhouse.Farmhouse, Farmhouse>(
                        Farmhouse.Key,
                        Farmhouse.DocKey,
                        Criticality.FarmhouseBreaking,
                        contentPack.Payload.Farmhouse
                    );
                }
                catch (ModelException e)
                {
                    _modelTree.AddError(e);
                }
            }

            _data = new(_modelTree, contentPackManager.PrototypeData);

            PostInitializationValidation();
        }

        /// <summary>
        /// Conducts post-initialization validation of the data in the root
        /// <see cref="DataHelper.Data"/> object.
        /// </summary>
        /// <remarks>
        /// <para>Not for use with prototype <see cref="DataHelper.Data"/>
        /// objects.</para>
        /// <para>Expected to add <see cref="ModelException"/>s using <see
        /// cref="ModelTree.AddError"/>.</para>
        /// </remarks>
        private void PostInitializationValidation()
        {
            ModelDictionary models = AllModels(_modelTree);
            FieldDictionary fields = FieldManager.AllFields(models);

            foreach (KeyValuePair<string, Model> model in models)
            {
                if (model.Value.PostInitValidator is not null)
                {
                    try
                    {
                        model.Value.PostInitValidator(
                            _data,
                            model.Key
                        );
                    }
                    catch (ModelException e)
                    {
                        _modelTree.AddError(e);
                    }
                }
            }

            FieldDictionary prototypeFields = FieldManager.AllFields(AllModels(_contentPackManager.PrototypeModelTree));

            foreach (KeyValuePair<string, Field> prototypeField in prototypeFields)
            {
                if (prototypeField.Value.PostInitValidator is not null)
                {
                    try
                    {
                        prototypeField.Value.PostInitValidator(
                            _data,
                            prototypeField.Key
                        );
                    }
                    catch (ModelException e)
                    {
                        _modelTree.AddError(e);
                    }
                }
            }
        }

        /// <summary>
        /// Returns a <see cref="ModelDictionary"/> of all Models associated
        /// with a <see cref="Models.ModelTree"/>.
        /// </summary>
        /// <param name="modelTree">The <see cref="Models.ModelTree"/> for
        /// which to return Models.</param>
        /// <returns>A <see cref="ModelDictionary"/>.</returns>
        /// <seealso cref="FieldManager.AllFields(Model)"/>
        /// <seealso cref="FieldManager.AllFields(ModelDictionary)"/>
        public static ModelDictionary AllModels(ModelTree modelTree)
        {
            ModelDictionary models = new();
            ModelTree? root = modelTree;

            if (root.Model is not null)
            {
                models.Add(root.Path, root.Model);
            }

            foreach (ModelTree child in root.Children)
            {
                ModelDictionary childModels = AllModels(child);

                foreach (KeyValuePair<string, Model> childModel in childModels)
                {
                    models.Add(childModel.Key, childModel.Value);
                }
            }

            return models;
        }
    }
}
