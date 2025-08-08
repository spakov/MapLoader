using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Fields.Enums;
using MapLoader.Fields.Exceptions.Internal;
using MapLoader.JModels;
using MapLoader.Models.Exceptions;
using MapLoader.Models.Exceptions.Internal;
using StardewModdingAPI;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json.Nodes;

namespace MapLoader.Models
{
    /// <summary>
    /// Used to represent Models in a hierarchical tree structure, representative
    /// of their configuration schema.
    /// </summary>
    internal class ModelTree
    {
        /// <summary>
        /// The format to use for list items.
        /// </summary>
        public const string ListItemFormat = "D3";

        /// <summary>
        /// The maximum list item that can exist based on <see
        /// cref="ListItemFormat"/>.
        /// </summary>
        private const int MaxListItem = 999;

        /// <summary>
        /// The key to use for prototype list items.
        /// </summary>
        private static readonly string s_listItem = I18n.Strings_ListItem();

        private readonly ModelManager _modelManager;
        private readonly ModelTree? _parent;
        private readonly string _key;
        private Model _model;
        private readonly FieldManager _fieldManager;
        private readonly List<ModelTree> _children;
        private readonly List<ModelException> _errors;

        private static List<Type>? s_enums = null;

        /// <summary>
        /// This <see cref="ModelTree"/>'s children ModelTrees.
        /// </summary>
        public List<ModelTree> Children => _children;

        /// <summary>
        /// A list of <see cref="ModelException"/>s to be presented to the user
        /// in a friendly way by <see cref="ModManager"/>.
        /// </summary>
        /// <remarks>This is a generated list; adding to it will do
        /// nothing. See <see cref="AddError"/> instead.</remarks>
        /// <seealso cref="Model.AddFieldError"/>
        public List<ModelException> Errors
        {
            get
            {
                List<ModelException> errorList = new();

                errorList.AddRange(_errors);

                foreach (ModelTree child in _children)
                {
                    errorList.AddRange(child.Errors);
                }

                return errorList;
            }
        }

        /// <summary>
        /// The <see cref="Fields.FieldManager"/> associated with this <see
        /// cref="ModelTree"/>.
        /// </summary>
        public FieldManager FieldManager => _fieldManager;

        /// <summary>
        /// Whether the <see cref="ModelTree"/>'s Model has been patched into
        /// the game.
        /// </summary>
        public bool IsPatched
        {
            get
            {
                bool unpatched = false;

                foreach (KeyValuePair<string, Model> model in ModelManager.AllModels(this))
                {
                    unpatched |= !model.Value.IsPatched;
                }

                return !unpatched;
            }
        }

        /// <summary>
        /// Whether this <see cref="ModelTree"/> is the tree root.
        /// </summary>
        public bool IsRoot => _parent is null;

        /// <summary>
        /// The key of this node used to build <see cref="Path"/>.
        /// </summary>
        public string Key => _key;

        /// <summary>
        /// The <see cref="Model"/> of this node.
        /// </summary>
        public Model Model => _model;

        /// <summary>
        /// The <see cref="Models.ModelManager"/> associated with this <see
        /// cref="ModelTree"/>.
        /// </summary>
        public ModelManager ModelManager => _modelManager;

        /// <summary>
        /// Whether this <see cref="ModelTree"/>'s parent is the tree root.
        /// </summary>
        public bool ParentIsRoot => _parent is not null && _parent._parent is null;

        /// <summary>
        /// The <see cref="Data"/> path of this <see cref="ModelTree"/>.
        /// </summary>
        public string Path
        {
            get
            {
                string path;
                List<string> keys = new();
                ModelTree? root = this;

                do
                {
                    keys.Insert(0, root.Key);
                    root = root._parent;
                } while (root is not null);

                path = string.Join(Data.PathSeparator, keys);

                return path.Equals(string.Empty)
                    ? Data.PathSeparator.ToString()
                    : path;
            }
        }

        /// <summary>
        /// <inheritdoc cref="s_listItem"/>
        /// </summary>
        public static string ListItem => s_listItem;

        /// <summary>
        /// Adds an error to the list of errors.
        /// </summary>
        /// <param name="error">The <see cref="ModelException"/> to add to the
        /// list.</param>
        /// <seealso cref="Errors"/>
        public void AddError(ModelException error) => _errors.Add(error);

        /// <inheritdoc cref="ModelManager.DeserializeJson"/>
        public static T DeserializeJson<T>(string file, Criticality criticality) where T : JModel => ModelManager.DeserializeJson<T>(file, criticality);

        /// <inheritdoc cref="ModelManager.Debug"/>
        public void Debug(string message) => _modelManager.Debug(message);

        /// <inheritdoc cref="ModelManager.Warn"/>
        public void Warn(string message) => _modelManager.Warn(message);

        /// <summary>
        /// Initializes a root <see cref="ModelTree"/>.
        /// </summary>
        /// <param name="modelManager">The <see cref="ModelManager"/> that owns the
        /// Models in this tree.</param>
        public ModelTree(ModelManager modelManager)
        {
            _modelManager = modelManager;
            _parent = null;
            _key = string.Empty;
            _model = new NullModel(this, new());
            _fieldManager = new(modelManager);
            _children = new();
            _errors = new();
        }

        /// <summary>
        /// Initializes a <see cref="ModelTree"/> as a branch on an existing
        /// tree.
        /// </summary>
        /// <param name="parent">This <see cref="ModelTree"/>'s parent.</param>
        /// <param name="key"><inheritdoc cref="Key" path="/summary"/></param>
        private ModelTree(ModelTree parent, string key) : this(parent.ModelManager)
        {
            _parent = parent;
            _key = key;
        }

        /// <summary>
        /// Initializes and adds a root Model to the tree.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="JModels.JModel"/>
        /// to use as a data source.</typeparam>
        /// <typeparam name="U">The type of <see cref="Models.Model"/> to
        /// initialize and add.</typeparam>
        /// <param name="key">The key associated with the new
        /// <see cref="ModelTree"/> branch.</param>
        /// <param name="docKey">The <see cref="ITranslationHelper"/> JSON key
        /// associated with the newly initialized Model.</param>
        /// <param name="criticality">The <see cref="Criticality"/> of any
        /// errors that are produced.</param>
        /// <param name="file">The config file to read from or <c>null</c> if
        /// building a prototype.</param>
        /// <returns>The newly added <see cref="ModelTree"/>.</returns>
        /// <seealso cref="MFarm.Farm"/>
        /// <seealso cref="MFarmhouse.Farmhouse"/>
        /// <seealso cref="MMap.Map"/>
        public ModelTree AddRootModel<T, U>(string key, string docKey, Criticality criticality = Criticality.NonBreaking, string? file = null) where T : JModel where U : RootModel<T>
        {
            ModelTree child;
            Model model;

            child = new(this, key);

            try
            {
                model = (U)Activator.CreateInstance(
                    typeof(U),
                    new object?[] {
                        child,
                        new Schema()
                        {
                            IsRequired = false,
                            DocKey = docKey,
                            IsPrototype = file is null
                        },
                        criticality,
                        file
                    }
                )!;
            }
            catch (TargetInvocationException e)
            {
                throw new ModelException(criticality, e.InnerException!.Message);
            }

            child._model = model;
            _children.Add(child);

            return child;
        }

        /// <summary>
        /// Initializes and adds a Model to the tree.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="JModel"/> to use as a
        /// data source.</typeparam>
        /// <typeparam name="U">The type of <see cref="Model"/> to
        /// create.</typeparam>
        /// <param name="key"><inheritdoc cref="AddRootModel"
        /// path="/param[@name='key']"/></param>
        /// <param name="jModel">The <see cref="JModel"/> to use as the data
        /// source for the new Model.</param>
        /// <param name="schema">The <see cref="Schema"/> to associate with the
        /// new Model.</param>
        /// <param name="criticality">The <see cref="Criticality"/> of any
        /// errors that are produced.</param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="Model.PostInitValidator" path="/summary"/></param>
        /// <param name="preventRecursion">Whether to prevent inifinite
        /// recursion when a Model references itself.</param>
        /// <returns><inheritdoc cref="AddRootModel"/></returns>
        /// <seealso cref="MFarm.Farm"/>
        /// <seealso cref="MFarmhouse.Farmhouse"/>
        /// <seealso cref="MMap.Map"/>
        public ModelTree? AddModel<T, U>(string key, T? jModel, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator = null, bool preventRecursion = false) where T : JModel where U : Model
        {
            if (jModel is null)
            {
                if (!schema.IsPrototype)
                {
                    return schema.IsRequired
                        ? throw new ModelRequiredException(criticality)
                        : null;
                }
            }

            if (!schema.IsPrototype)
            {
                if (schema.MutexKey is not null)
                {
                    List<string> mutexModels = new();

                    foreach (ModelTree modelTree in _children)
                    {
                        if (modelTree.Equals(this))
                        {
                            continue;
                        }

                        if (modelTree.Model.Schema.MutexKey is null)
                        {
                            continue;
                        }

                        if (modelTree.Model.Schema.MutexKey.Equals(schema.MutexKey))
                        {
                            mutexModels.Add(modelTree.Path);
                        }
                    }

                    if (mutexModels.Count > 0)
                    {
                        throw new ModelMutexException(criticality, $"{Path}{Data.PathSeparator}{key}", string.Join(", ", mutexModels));
                    }
                }
            }

            ModelTree child;
            Model model;

            child = new(this, key);

            try
            {
                model = !(schema.IsPrototype && preventRecursion)
                    ? (U)Activator.CreateInstance(typeof(U), new object?[] { child, jModel, schema, criticality, postInitValidator })!
                    : (U)Activator.CreateInstance(typeof(U), new object?[] { child, schema, criticality, postInitValidator })!;
            }
            catch (TargetInvocationException e)
            {
                throw e.InnerException!;
            }

            child._model = model;
            _children.Add(child);

            return child;
        }

        /// <summary>
        /// Initializes and adds a list of Models to the tree.
        /// </summary>
        /// <remarks>Initializes and adds a new <see cref="ListModel"/> to the
        /// newly created child node. Grandchild nodes contain the newly
        /// created Models.</remarks>
        /// <typeparam name="T">The type of <see cref="List{T}"/> of <see
        /// cref="JModel"/>s to use as a data source.</typeparam>
        /// <typeparam name="U">The type of <see cref="Model"/>s to
        /// create.</typeparam>
        /// <param name="key">The key associated with this list of Models,
        /// which corresponds to the key used in the configuration
        /// JSON.</param>
        /// <param name="jModelList">The <see cref="List{T}"/> of <see
        /// cref="JModel"/>s to use as the data sources for the
        /// new Models.</param>
        /// <param name="schema">The <see cref="Schema"/> to associate with the
        /// new Models.</param>
        /// <param name="criticality"><inheritdoc cref="AddModel"
        /// path="/param[@name='criticality']"/></param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="Model.PostInitValidator" path="/summary"/></param>
        /// <returns><inheritdoc cref="AddRootModel"/></returns>
        /// <exception cref="ModelRequiredException"></exception>
        public ModelTree? AddList<T, U>(string key, List<T>? jModelList, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator = null) where T : JModel where U : Model
        {
            if (jModelList is null)
            {
                if (!schema.IsPrototype)
                {
                    return schema.IsRequired
                        ? throw new ModelRequiredException(criticality)
                        : null;
                }
            }

            ModelTree child;

            child = new(this, key);

            if (schema.IsPrototype)
            {
                ModelTree grandchild;
                U model;

                grandchild = new(child, key: s_listItem);
                model = (U)Activator.CreateInstance(typeof(U), new object?[] { grandchild, null, schema, criticality, postInitValidator })!;
                grandchild._model = model;
                child.Children.Add(grandchild);
            }
            else
            {
                if (jModelList is not null)
                {
                    int i = 0;
                    foreach (T jModel in jModelList)
                    {
                        if (i > MaxListItem)
                        {
                            throw new ModelListOutOfBoundsException(criticality, MaxListItem);
                        }

                        ModelTree grandchild;
                        U model;

                        grandchild = new(child, key: i.ToString(ListItemFormat));
                        model = (U)Activator.CreateInstance(typeof(U), new object?[] { grandchild, jModel, schema, criticality, postInitValidator })!;
                        grandchild._model = model;
                        child.Children.Add(grandchild);

                        i++;
                    }
                }
            }

            child._model = new ListModel(child, schema);
            _children.Add(child);

            return child;
        }

        /// <summary>
        /// Converts this <see cref="ModelTree"/> to a JSON document.
        /// </summary>
        /// <param name="asRuntime">Whether to populate values with runtime
        /// values, if <c>true</c>, or to populate values with configuration
        /// schema documentation, if <c>false</c>.</param>
        /// <param name="wrapInObject">Whether to wrap the generated document
        /// in another <see cref="JsonObject"/>, which is useful during
        /// recursive calls for formatting purposes.</param>
        /// <returns>Either a <see cref="JsonObject"/>, for models, or a <see
        /// cref="JsonArray"/>, for lists, both of which are <see
        /// cref="JsonNode"/>s.</returns>
        /// <seealso cref="JsonUtil.Json"/>
        public JsonNode ToJson(bool asRuntime, bool wrapInObject = true)
        {
            if (!_model.GetType().Equals(typeof(ListModel)))
            {
                JsonObject document;
                JsonObject model = new();

                if (!asRuntime && _parent is not null)
                {
                    model["$comment"] = GenerateDescription();
                }

                foreach (KeyValuePair<string, Field> field in FieldManager.AllFields(_model))
                {
                    if (field.Value.Type.Equals(typeof(string)))
                    {
                        model[field.Value.Key] = asRuntime
                            ? (string)field.Value.Value
                            : field.Value.Description;
                    }

                    if (field.Value.Type.Equals(typeof(int)))
                    {
                        model[field.Value.Key] = asRuntime
                            ? (int)field.Value.Value
                            : field.Value.Description;
                    }

                    if (field.Value.Type.Equals(typeof(bool)))
                    {
                        model[field.Value.Key] = asRuntime
                            ? (bool)field.Value.Value
                            : field.Value.Description;
                    }

                    if (field.Value.Type.IsEnum)
                    {
                        model[field.Value.Key] = asRuntime
                            ? field.Value.Value.ToString()
                            : field.Value.Description;
                    }
                }

                foreach (ModelTree modelTree in Children)
                {
                    model[modelTree.Key] = modelTree.ToJson(asRuntime, wrapInObject: false);
                }

                document = wrapInObject
                    ? new()
                    {
                        [_key] = model
                    }
                    : model;

                return document;
            }
            else
            {
                JsonArray model = new();

                foreach (ModelTree modelTree in Children)
                {
                    model.Add(modelTree.ToJson(asRuntime, wrapInObject: false));
                }

                return wrapInObject
                    ? new JsonObject()
                    {
                        [_key] = model
                    }
                    : model;
            }
        }

        /// <summary>
        /// Produces JSON Schema describing <see cref="Model"/>.
        /// </summary>
        /// <returns>A <see cref="JsonObject"/>.</returns>
        /// <param name="root">Whether this is the root recursive
        /// invocation.</param>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        public JsonObject ToJsonSchema(bool root = true)
        {
            JsonObject document;
            JsonObject properties;
            List<string> required;
            Dictionary<string, List<string>> mutexSets;
            JsonArray allOf;

            document = new();
            properties = new();
            required = new();
            mutexSets = new();
            allOf = new();

            if (root)
            {
                s_enums = new();

                document["$schema"] = "https://json-schema.org/draft/2020-12/schema";

                Version version = Assembly.GetExecutingAssembly().GetName().Version!;
                document["$id"] = $"https://sm.spakov.com/{version.Major}.{version.Minor}/schema.json";
            }

            document["type"] = _model.GetType().Equals(typeof(ListModel))
                ? (JsonNode?)"array"
                : (JsonNode?)"object";

            foreach (KeyValuePair<string, Field> field in _fieldManager.Fields)
            {
                if (field.Value.Schema.IsRequired)
                {
                    required.Add(field.Key);
                }

                JsonObject property = new();

                if (field.Value.Schema.DocKey is not null)
                {
                    property["description"] = _fieldManager.DocKey(field.Value.Schema.DocKey);
                }

                if (!field.Value.Type.IsEnum)
                {
                    string? type = null;

                    if (field.Value.Type.Equals(typeof(string)))
                    {
                        type = "string";
                    }
                    else if (field.Value.Type.Equals(typeof(int)))
                    {
                        type = "integer";
                    }
                    else if (field.Value.Type.Equals(typeof(bool)))
                    {
                        type = "boolean";
                    }

                    if (type is null)
                    {
                        throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, field.Value.Type.Name);
                    }

                    property["type"] = type;

                    if (field.Value.Schema.DefaultValue is not null)
                    {
                        if (!field.Value.Schema.DefaultValue.GetType().Equals(typeof(NullDefaultValue)))
                        {
                            if (field.Value.Type.Equals(typeof(string)))
                            {
                                property["default"] = (string)field.Value.Schema.DefaultValue;
                            }
                            else if (field.Value.Type.Equals(typeof(int)))
                            {
                                property["default"] = (int)field.Value.Schema.DefaultValue;
                            }
                            else if (field.Value.Type.Equals(typeof(bool)))
                            {
                                property["default"] = (bool)field.Value.Schema.DefaultValue;
                            }
                        }
                    }

                    if (field.Value.Type.Equals(typeof(string)))
                    {
                        if (field.Value.Schema.IllegalCharacters is not null)
                        {
                            property["not"] = new JsonObject()
                            {
                                ["pattern"] = $"[{field.Value.Schema.IllegalCharacters}]"
                            };
                        }
                    }

                    if (field.Value.Type.Equals(typeof(int)))
                    {
                        if (field.Value.Schema.MinimumValue is not null)
                        {
                            property["minimum"] = field.Value.Schema.MinimumValue;
                        }

                        if (field.Value.Schema.MaximumValue is not null)
                        {
                            property["maximum"] = field.Value.Schema.MaximumValue;
                        }
                    }
                }
                else
                {
                    if (s_enums is null)
                    {
                        throw new InternalModelToJsonSchemaInvocationException(Criticality.ModBreaking);
                    }

                    s_enums.Add(field.Value.Type);

                    property["$ref"] = $"#/$defs/{field.Value.Type.Name}";
                }

                properties[field.Key] = property;

                if (field.Value.Schema.MutexKey is not null)
                {
                    if (!mutexSets.ContainsKey(field.Value.Schema.MutexKey))
                    {
                        mutexSets[field.Value.Schema.MutexKey] = new();
                    }

                    mutexSets[field.Value.Schema.MutexKey].Add(field.Key);
                }
            }

            foreach (ModelTree modelTree in _children)
            {
                if (modelTree.Model.GetType().Equals(typeof(NullModel)))
                {
                    continue;
                }
                else
                {
                    properties[modelTree.Key] = modelTree.ToJsonSchema(root: false);

                    if (modelTree.Model.Schema.DocKey is not null)
                    {
                        properties[modelTree.Key]!["description"] = _modelManager.DocKey(modelTree.Model.Schema.DocKey);
                    }

                    if (modelTree.Model.Schema.MutexKey is not null)
                    {
                        if (!mutexSets.ContainsKey(modelTree.Model.Schema.MutexKey))
                        {
                            mutexSets[modelTree.Model.Schema.MutexKey] = new();
                        }

                        mutexSets[modelTree.Model.Schema.MutexKey].Add(modelTree.Key);
                    }
                }
            }

            foreach (KeyValuePair<string, List<string>> mutexSet in mutexSets)
            {
                foreach (string requiredKey in mutexSet.Value)
                {
                    JsonArray ifRequired = new();
                    JsonArray thenIfNotRequired = new();

                    ifRequired.Add(requiredKey);

                    foreach (string notRequiredKey in mutexSet.Value)
                    {
                        if (notRequiredKey.Equals(requiredKey))
                        {
                            continue;
                        }

                        thenIfNotRequired.Add(notRequiredKey);
                    }

                    allOf.Add(
                        new JsonObject()
                        {
                            ["if"] = new JsonObject()
                            {
                                ["required"] = ifRequired
                            },
                            ["then"] = new JsonObject()
                            {
                                ["not"] = new JsonObject()
                                {
                                    ["required"] = thenIfNotRequired
                                }
                            }
                        }
                    );
                }
            }

            if (_model.GetType().Equals(typeof(ListModel)))
            {
                document["items"] = _children[0].ToJsonSchema(root: false);
            }
            else
            {
                document["properties"] = properties;
            }

            document["required"] = new JsonArray();

            foreach (string requiredProperty in required)
            {
                document["required"]!.AsArray().Add(requiredProperty);
            }

            if (allOf.Count > 0)
            {
                document["allOf"] = allOf;
            }

            if (root)
            {
                if (s_enums is null)
                {
                    throw new InternalModelToJsonSchemaInvocationException(Criticality.ModBreaking);
                }

                document["$defs"] = new JsonObject();

                foreach (Type @enum in s_enums)
                {
                    JsonObject def = new()
                    {
                        ["description"] = _modelManager.DocKey(ValidChoices.DocKey(@enum)),
                        ["type"] = "string",
                        ["anyOf"] = new JsonArray()
                    };

                    foreach (string choice in Enum.GetNames(@enum))
                    {
                        def["anyOf"]!.AsArray().Add(
                            new JsonObject()
                            {
                                ["const"] = choice
                            }
                        );
                    }

                    document["$defs"]![@enum.Name] = def;
                }
            }

            return document;
        }

        /// <summary>
        /// Generates a Model's configuration schema description.
        /// </summary>
        /// <returns>Configuration schema description.</returns>
        private string GenerateDescription()
        {
            List<string> description = new();

            if (_model.Schema.IsRequired)
            {
                description.Add($"{I18n.DocGen_Required()}.");
            }
            else
            {
                description.Add($"{I18n.DocGen_Optional()}.");
            }

            if (_model.Schema.DocKey is not null)
            {
                description.Add(_modelManager.DocKey(_model.Schema.DocKey));
            }

            if (_model.Schema.MutexKey is not null)
            {
                List<string> mutexModels = new();

                foreach (ModelTree modelTree in _children)
                {
                    if (modelTree.Equals(this))
                    {
                        continue;
                    }

                    if (modelTree.Key.Equals(_model.Schema.MutexKey))
                    {
                        mutexModels.Add(modelTree.Key);
                    }
                }

                description.Add(I18n.DocGen_Model_MutexKey(string.Join(", ", mutexModels)));
            }

            return string.Join(' ', description);
        }
    }
}
