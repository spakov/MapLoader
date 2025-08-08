using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Exceptions;
using MapLoader.Fields.Exceptions.Internal;
using MapLoader.Models;
using MapLoader.SMAPI.ContentPacks;
using System;
using System.Collections.Generic;

namespace MapLoader.Fields
{
    /// <summary>
    /// Manages initialization of <see cref="Field"/> objects for a <see
    /// cref="ModelTree"/>.
    /// </summary>
    internal class FieldManager
    {
        private readonly ModelManager _modelManager;
        private readonly FieldDictionary _fields;

        /// <inheritdoc cref="ModelManager.ContentPackPayload"/>
        public Payload? ContentPackPayload => _modelManager.ContentPackPayload;

        /// <summary>
        /// The <see cref="FieldDictionary"/> containing the <see
        /// cref="Field"/>s managed by this <see cref="FieldManager"/>.
        /// </summary>
        public FieldDictionary Fields => _fields;

        /// <inheritdoc cref="ModelManager.DocKey"/>
        public string DocKey(string key) => _modelManager.DocKey(key);

        /// <summary>
        /// Initializes a <see cref="FieldManager"/>.
        /// </summary>
        /// <param name="modelManager">The <see cref="ModelManager"/>
        /// associated with this <see cref="FieldManager"/>.</param>
        public FieldManager(ModelManager modelManager)
        {
            this._modelManager = modelManager;
            _fields = new();
        }

        /// <summary>
        /// Adds a Field.
        /// </summary>
        /// <typeparam name="T">The nominal type of this field's
        /// value.</typeparam>
        /// <param name="modelTree">The <see cref="ModelTree"/> that owns this
        /// Field's <see cref="FieldManager"/>.</param>
        /// <param name="key"><inheritdoc cref="Field.Key"
        /// path="/summary"/></param>
        /// <param name="value"><inheritdoc cref="Field.Value"
        /// path="/summary"/></param>
        /// <param name="schema"><inheritdoc cref="Field.Schema"
        /// path="/summary"/></param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="Field.PostInitValidator" path="/summary"/></param>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        /// <exception cref="FieldValueRequiredException"></exception>
        public void Add<T>(ModelTree modelTree, string key, object? value, Schema schema, Action<Data, string>? postInitValidator)
        {
            if (
                !(
                    typeof(T).Equals(typeof(string))
                    || typeof(T).Equals(typeof(int))
                    || typeof(T).Equals(typeof(bool))
                    || typeof(T).IsEnum
                )
            )
            {
                throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, typeof(T).Name);
            }

            if (!schema.IsPrototype)
            {
                if (value is null)
                {
                    if (schema.IsRequired)
                    {
                        throw new FieldValueRequiredException();
                    }
                    else
                    {
                        return;
                    }
                }

                if (schema.MutexKey is not null)
                {
                    List<string> mutexFields = new();

                    foreach (KeyValuePair<string, Field> field in _fields)
                    {
                        if (field.Value.Schema.MutexKey is null)
                        {
                            continue;
                        }

                        if (field.Value.Schema.MutexKey.Equals(schema.MutexKey))
                        {
                            mutexFields.Add($"{modelTree.Path}{Data.PathSeparator}{field.Key}");
                        }
                    }

                    if (mutexFields.Count > 0)
                    {
                        throw new FieldMutexException(string.Join(' ', mutexFields));
                    }
                }
            }

            _fields[key] = new(this, modelTree, typeof(T), key, value, schema, postInitValidator);
        }

        /// <summary>
        /// Returns a <see cref="FieldDictionary"/> of all Fields associated
        /// with Models contained in a <see cref="ModelDictionary"/>.
        /// </summary>
        /// <param name="models">The <see cref="ModelDictionary"/> for which to
        /// return fields.</param>
        /// <returns>A <see cref="FieldDictionary"/>.</returns>
        public static FieldDictionary AllFields(ModelDictionary models)
        {
            FieldDictionary fields = new();

            foreach (KeyValuePair<string, Model> model in models)
            {
                foreach (KeyValuePair<string, Field> field in model.Value.ModelTree.FieldManager!._fields)
                {
                    fields.Add(field.Value.Path, field.Value);
                }
            }

            return fields;
        }

        /// <summary>
        /// Returns a <see cref="FieldDictionary"/> of all Fields associated
        /// with a <see cref="Model"/>.
        /// </summary>
        /// <param name="model">The <see cref="Model"/> for which to return
        /// Fields.</param>
        /// <returns>A <see cref="FieldDictionary"/>.</returns>
        /// <seealso cref="ModelManager.AllModels"/>
        public static FieldDictionary AllFields(Model model)
        {
            FieldDictionary fields = new();

            foreach (KeyValuePair<string, Field> field in model.ModelTree.FieldManager!._fields)
            {
                fields.Add(field.Value.Path, field.Value);
            }

            return fields;
        }
    }
}
