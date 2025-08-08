using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Fields.Enums;
using MapLoader.Fields.Exceptions;
using MapLoader.JModels;
using MapLoader.Models.Exceptions;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace MapLoader.Models
{
    /// <summary>
    /// Represents a model, which contains <see cref="Field"/>s, and is
    /// analogous to a JSON configuration model.
    /// </summary>
    /// <remarks>
    /// <para>The <see cref="Model"/> class is used by the mod to populate
    /// properties that were serialized into corresponding
    /// <see cref="JModel"/>s.</para>
    /// <para>A <see cref="Model"/> implements no fields;
    /// rather, they use the
    /// <see cref="AddField"/>, <see cref="AddModel"/>, and <see
    /// cref="AddList"/> methods to populate <see cref="Model"/>s and <see
    /// cref="Field"/>s with configuration data.</para>
    /// <para><see cref="Model"/>s can be prototypes: these are used to
    /// generate the configuration schema and contain no data.</para>
    /// </remarks>
    internal abstract class Model : IDataMember
    {
        private readonly ModelTree _modelTree;
        protected readonly Schema schema;
        private readonly Action<Data, string>? _postInitValidator;
        protected readonly Criticality criticality;

        /// <summary>
        /// The <see cref="MapLoader.Exceptions.Criticality"/> of any errors
        /// that are produced in this Model.
        /// </summary>
        public Criticality Criticality => criticality;

        /// <summary>
        /// Whether the Model has been patched into the game.
        /// </summary>
        public bool IsPatched
        {
            get
            {
                bool unpatched = false;

                foreach (KeyValuePair<string, Field> field in FieldManager.AllFields(this))
                {
                    unpatched |= !field.Value.IsPatched;
                }

                return !unpatched;
            }
        }

        /// <summary>
        /// The <see cref="Models.ModelTree"/> that contains this Model.
        /// </summary>
        public ModelTree ModelTree => _modelTree;

        /// <summary>
        /// The path of this Model, as used by <see cref="Data"/>.
        /// </summary>
        public string Path => _modelTree is null ? Data.PathSeparator.ToString() : _modelTree.Path;

        /// <summary>
        /// An <see cref="Action{T1, T2}"/> to invoke after the <see
        /// cref="Data"/> object is initialized to validate the mod state with
        /// respect to the Model, where the first argument is the <see
        /// cref="Data"/> object and the second argument is the Model's <see
        /// cref="Data"/> path.
        /// </summary>
        /// <remarks>
        /// <para>These are run against the <em>non-prototype</em> Models, and
        /// this <see cref="Action{T1, T2}"/> receives the non-prototype <see
        /// cref="Data"/> object.</para>
        /// <para>Expected to throw a <see cref="ModelException"/> suitable for
        /// presentation to the user if validation fails.</para>
        /// </remarks>
        public Action<Data, string>? PostInitValidator => _postInitValidator;

        /// <summary>
        /// The <see cref="Fields.Schema"/> that describes this Model.
        /// </summary>
        public Schema Schema => schema;

        /// <summary>
        /// The value of this Model, which is the Model itself.
        /// </summary>
        /// <remarks>Required by <see cref="IDataMember"/>.</remarks>
        public object Value => this;

        /// <summary>
        /// Initializes a Model, setting its <paramref name="modelTree"/> to a
        /// <see cref="Models.ModelTree"/> and its <see cref="Models.Schema"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="ModelTree"
        /// path="/summary"/></param>
        /// <param name="schema"><inheritdoc cref="Schema"
        /// path="/summary"/></param>
        /// <param name="criticality"><inheritdoc cref="Criticality"
        /// path="/summary"/></param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="PostInitValidator" path="/summary"/></param>
        protected Model(ModelTree modelTree, Schema schema, Criticality criticality, Action<Data, string>? postInitValidator)
        {
            _modelTree = modelTree;
            this.schema = schema;
            this.criticality = criticality;
            _postInitValidator = postInitValidator;
        }

        /// <summary>
        /// Generates a JSON document describing the Model's runtime configuration.
        /// </summary>
        /// <returns><inheritdoc/></returns>
        public JsonObject GenerateRuntimeJson() => ToJson(asRuntime: true);

        /// <summary>
        /// Generates a JSON document describing the Model's configuration schema.
        /// </summary>
        /// <returns><inheritdoc/></returns>
        public JsonObject GenerateSchemaJson() => ToJson(asRuntime: false);

        /// <summary>
        /// Generates a JSON document describing the JSON Schema of the Model.
        /// </summary>
        /// <returns>A JSON document.</returns>
        public JsonObject GenerateSchemaJsonSchema() => _modelTree.ToJsonSchema();

        /// <summary>
        /// Adds a <see cref="Field"/> to the Model.
        /// </summary>
        /// <remarks>This corresponds to a field in a <see cref="JModel"/>,
        /// which corresponds to a field (i.e., key-value pair) in the
        /// configuration JSON.</remarks>
        /// <typeparam name="T">The type of the Field to add.</typeparam>
        /// <param name="key">They Field's key, which corresponds to the key
        /// used in the configuration JSON.</param>
        /// <param name="value">The Field's value, which is intended to come
        /// from the Model's corresponding <see cref="JModel"/>.</param>
        /// <param name="schema">The <see cref="Fields.Schema"/> associated
        /// with the Field.</param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="Field.PostInitValidator" path="/summary"/></param>
        /// <seealso cref="Field"/>
        protected void AddField<T>(string key, object? value, Fields.Schema schema, Action<Data, string>? postInitValidator = null)
        {
            schema.IsPrototype = this.schema.IsPrototype;

            try
            {
                _modelTree.FieldManager!.Add<T>(_modelTree, key, value, schema, postInitValidator);
            }
            catch (FieldException e)
            {
                AddFieldError(e, key, value, schema);
            }
        }

        /// <summary>
        /// Adds a <see cref="Model"/> to the Model.
        /// </summary>
        /// <remarks>This corresponds to a <see cref="JModel"/>, which
        /// corresponds to a model (i.e., object) in the configuration
        /// JSON.</remarks>
        /// <typeparam name="T">The <see cref="JModel"/> type to use as a
        /// source.</typeparam>
        /// <typeparam name="U">The <see cref="Model"/> type to use when
        /// populating data.</typeparam>
        /// <param name="key">The Model's key, which corresponds to the key
        /// used in the configuration JSON.</param>
        /// <param name="jModel">The <see cref="JModel"/> from which to
        /// read data.</param>
        /// <param name="schema">The <see cref="Models.Schema"/> associated
        /// with this Model.</param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="PostInitValidator" path="/summary"/></param>
        /// <param name="preventRecursion"><inheritdoc
        /// cref="ModelTree.AddModel"
        /// path="/param[@name='preventRecursion']"/></param>
        protected void AddModel<T, U>(string key, T? jModel, Schema schema, Action<Data, string>? postInitValidator = null, bool preventRecursion = false) where T : JModel where U : Model
        {
            schema.IsPrototype = this.schema.IsPrototype;

            try
            {
                _modelTree.AddModel<T, U>(key, jModel, schema, criticality, postInitValidator, preventRecursion);
            }
            catch (ModelRequiredException e)
            {
                _modelTree.AddError(new ModelException(criticality, I18n.Error_Model_Template(_modelTree.Path, key, e.Message)));
            }
            catch (InternalException e)
            {
                _modelTree.AddError(new ModelException(e.Criticality, e.Message));
            }
        }

        /// <summary>
        /// Adds a <see cref="List{T}"/> to the Model.
        /// </summary>
        /// <remarks>This corresponds to a <see cref="List{T}"/> in a
        /// <see cref="JModel"/>, which corresponds to a list (i.e., array) in
        /// the configuration JSON.</remarks>
        /// <typeparam name="T"><inheritdoc cref="AddModel"
        /// path="/typeparam[@name='T']"/></typeparam>
        /// <typeparam name="U">The <see cref="Model"/> type to use when
        /// populating data, and also as a generic type for <see
        /// cref="List{T}"/>.</typeparam>
        /// <param name="key">The list's key, which corresponds to the key used
        /// in the configuraiton JSON.</param>
        /// <param name="jModelList">The <see cref="List{T}"/> of
        /// <see cref="JModel"/>s from which to read data.</param>
        /// <param name="schema">The <see cref="Models.Schema"/> associated
        /// with the Models in this list.</param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="PostInitValidator" path="/summary"/></param>
        protected void AddList<T, U>(string key, List<T>? jModelList, Schema schema, Action<Data, string>? postInitValidator = null) where T : JModel where U : Model
        {
            schema.IsPrototype = this.schema.IsPrototype;

            try
            {
                _modelTree.AddList<T, U>(key, jModelList, schema, criticality, postInitValidator);
            }
            catch (ModelRequiredException e)
            {
                _modelTree.AddError(new ModelException(criticality, I18n.Error_Model_Template(_modelTree.Path, key, e.Message)));
            }
        }

        /// <summary>
        /// Converts a Model to JSON.
        /// </summary>
        /// <param name="asRuntime">Whether to populate values with runtime
        /// values, if <c>true</c>, or to populate values with configuration
        /// schema descriptions, if <c>false</c>.</param>
        /// <returns>JSON document.</returns>
        /// <seealso cref="Field.ToJson(bool)"/>
        private JsonObject ToJson(bool asRuntime) => (JsonObject)_modelTree.ToJson(asRuntime, wrapInObject: !(_modelTree.IsRoot || _modelTree.ParentIsRoot));

        /// <summary>
        /// Converts any <see cref="FieldException"/>s thrown while adding a
        /// field to a human-readable string that is added to a list to be
        /// presented by <see cref="ModManager"/>.
        /// </summary>
        /// <param name="e">The caught FieldException.</param>
        /// <param name="key">The key for which the FieldException was
        /// generated.</param>
        /// <param name="value">The value of the Field that generated the
        /// FieldException.</param>
        /// <param name="schema">The <see cref="Field.Schema"/> associated with
        /// the Field that generated the FieldException.</param>
        private void AddFieldError(FieldException e, string key, object? value, Fields.Schema schema)
        {
            if (e.GetType().Equals(typeof(FieldAudioCueNotFoundException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: string.Empty
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldFileNotFoundException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: string.Empty
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldIllegalCharactersException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: I18n.Error_Field_IllegalCharacters(schema.IllegalCharacters)
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldInvalidValueException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: I18n.Error_Field_InvalidValue(
                                string.Join(
                                    ", ",
                                    ValidChoices.PrettyPrint(schema.ValidChoices!)
                                )
                            )
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldItemNotFoundException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: string.Empty
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldMutexException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Quoted(
                            _modelTree.Path,
                            key,
                            value,
                            I18n.Error_Model_Field_Mutex(
                                Path,
                                ((FieldMutexException)e).Paths
                            ),
                            details: string.Empty
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldTypeMismatchException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Descriptive(
                            _modelTree.Path,
                            key,
                            value is null
                                ? "\"\""
                                : value.GetType().Equals(typeof(string))
                                    ? $"\"{value}\""
                                    : value,
                            I18n.Error_Field_Template_Descriptive_TypeMismatch(
                                ((FieldTypeMismatchException)e).ExpectedType,
                                ((FieldTypeMismatchException)e).InferredType
                            )
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldUnsupportedTypeException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Descriptive(
                            _modelTree.Path,
                            key,
                            value: I18n.Error_Field_NotAValidValue(),
                            I18n.Error_Field_Template_Descriptive_TypeMismatch(
                                ((FieldUnsupportedTypeException)e).ExpectedType,
                                ((FieldUnsupportedTypeException)e).InferredType
                            )
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldValueRequiredException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Null(
                            _modelTree.Path,
                            key,
                            e.Message
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldValueTooLargeException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Unquoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: I18n.Error_Field_TooLarge(schema.MaximumValue)
                        )
                    )
                );
                return;
            }

            if (e.GetType().Equals(typeof(FieldValueTooSmallException)))
            {
                _modelTree.AddError(
                    new ModelException(
                        criticality,
                        I18n.Error_Field_Template_Unquoted(
                            _modelTree.Path,
                            key,
                            value,
                            e.Message,
                            details: I18n.Error_Field_TooSmall(schema.MinimumValue)
                        )
                    )
                );
                return;
            }

            _modelTree.AddError(
                new ModelException(
                    criticality,
                    I18n.Error_Field_Template_Default(
                        _modelTree.Path,
                        key,
                        value
                    )
                )
            );
        }
    }
}
