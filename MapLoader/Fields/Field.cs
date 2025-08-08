using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.Fields.Exceptions;
using MapLoader.Fields.Exceptions.Internal;
using MapLoader.JsonUtil;
using MapLoader.Models;
using StardewValley;
using StardewValley.GameData;
using StardewValley.GameData.BigCraftables;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Pants;
using StardewValley.GameData.Shirts;
using StardewValley.GameData.Tools;
using StardewValley.GameData.Weapons;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace MapLoader.Fields
{
    /// <summary>
    /// Encapsulates a field as read from the user's configuration file.
    /// </summary>
    /// <remarks>
    /// <para>Fields are stored in a <see cref="FieldDictionary"/>, which are
    /// in turn managed by a <see cref="FieldManager"/>, which is encapsulated
    /// in a <see cref="Models.ModelTree"/>. Fields are accessed using a <see
    /// cref="Data"/> object.</para>
    /// <para>Supported types include <see cref="string"/>, <see cref="int"/>,
    /// <see cref="bool"/>, and an <see cref="Enum"/> defined in
    /// <see cref="ValidChoices"/>.</para>
    /// </remarks>
    internal class Field : IDataMember
    {
        private readonly FieldManager _fieldManager;
        private readonly ModelTree _modelTree;
        private readonly Type _type;
        private readonly string _key;
        private readonly object _value;
        private readonly Schema _schema;
        private readonly Action<Data, string>? _postInitValidator;
        private bool _isPatched;

        /// <summary>
        /// The configuration schema description of the Field.
        /// </summary>
        public string Description => GenerateDescription();

        /// <summary>
        /// Whether the Field has been patched into the game.
        /// </summary>
        public bool IsPatched => _isPatched;

        /// <summary>
        /// The key of the Field, equivalent to its field key in the
        /// configuration file.
        /// </summary>
        public string Key => _key;

        /// <summary>
        /// The <see cref="Models.ModelTree"/> with which this Field is
        /// associated.
        /// </summary>
        public ModelTree ModelTree => _modelTree;

        /// <summary>
        /// The Field's configuration path, as used by <see cref="Data"/>.
        /// </summary>
        public string Path => $"{_modelTree.Path}{Data.PathSeparator}{_key}";

        /// <summary>
        /// An <see cref="Action{T1, T2}"/> to invoke after the <see
        /// cref="Data"/> object is initialized to validate the mod state with
        /// respect to the Field, where the first argument is the <see
        /// cref="Data"/> object and the second argument is the Field's <see
        /// cref="Data"/> path.
        /// </summary>
        /// <remarks>
        /// <para>These are run against the <em>prototype</em> Fields, but this
        /// <see cref="Action{T1, T2, T3}"/> receives the non-prototype <see
        /// cref="Data"/> object.</para>
        /// <para>Expected to throw a <see
        /// cref="Models.Exceptions.ModelException"/> suitable for presentation
        /// to the user if validation fails.</para>
        /// </remarks>
        public Action<Data, string>? PostInitValidator => _postInitValidator;

        /// <summary>
        /// The <see cref="Fields.Schema"/> describing this Field.
        /// </summary>
        public Schema Schema => _schema;

        /// <summary>
        /// The nominal type of this Field's value, as dictated by the generic
        /// type of <see cref="Model.AddField"/>.
        /// </summary>
        public Type Type => _type;

        /// <summary>
        /// The Field's value.
        /// </summary>
        public object Value => _value;

        /// <summary>
        /// Initializes a new <see cref="Field"/> and validates it against the
        /// properties set in its <see cref="Schema"/>.
        /// </summary>
        /// <param name="modelTree"><inheritdoc cref="ModelTree"
        /// path="/summary"/></param>
        /// <param name="type"><inheritdoc cref="Type"
        /// path="/summary"/></param>
        /// <param name="key"><inheritdoc cref="Key" path="/summary"/></param>
        /// <param name="value"><inheritdoc cref="Value"
        /// path="/summary"/></param>
        /// <param name="schema"><inheritdoc cref="Schema"
        /// path="/summary"/></param>
        /// <param name="postInitValidator"><inheritdoc
        /// cref="PostInitValidator" path="/summary"/></param>
        /// <param name="fieldManager">The <see cref="FieldManager"/>
        /// associated with this <see cref="Field"/>.</param>
        /// <exception cref="FieldUnsupportedTypeException"></exception>
        /// <exception cref="FieldTypeMismatchException"></exception>
        /// <exception cref="FieldIllegalCharactersException"></exception>
        /// <exception cref="FieldValueTooSmallException"></exception>
        /// <exception cref="FieldValueTooLargeException"></exception>
        /// <exception cref="FieldInvalidValueException"></exception>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        public Field(FieldManager fieldManager, ModelTree modelTree, Type type, string key, object? value, Schema schema, Action<Data, string>? postInitValidator)
        {
            _fieldManager = fieldManager;
            _modelTree = modelTree;
            _type = type;
            _key = key;
            _schema = schema;
            _postInitValidator = postInitValidator;

            ValidateSchema(type, schema);

            if (!schema.IsPrototype)
            {
                if (value!.GetType().Equals(typeof(JsonDeserializationException)))
                {
                    throw new FieldUnsupportedTypeException(type, ((JsonDeserializationException)value).InferredType);
                }

                if (!type.Equals(value.GetType()))
                {
                    // Allow conversion of strings to enums, but nothing else
                    if (!(type.IsEnum && value!.GetType().Equals(typeof(string))))
                    {
                        throw new FieldTypeMismatchException(type, value.GetType());
                    }
                }
            }

            if (type.Equals(typeof(string)))
            {
                if (!schema.IsPrototype)
                {
                    if (schema.IsFile)
                    {
                        if (!File.Exists($"{fieldManager.ContentPackPayload!.AbsoluteAssetsBasePath}/{value}"))
                        {
                            throw new FieldFileNotFoundException();
                        }
                    }

                    if (schema.IsAudioCue)
                    {
                        if (!Game1.soundBank.Exists((string)value!))
                        {
                            throw new FieldAudioCueNotFoundException();
                        }
                    }

                    if (schema.ItemType is not null)
                    {
                        Item? item = null;
                        string itemID = ((string)value!).Contains('(') && !schema.ItemType.Equals(ItemType.Qualified)
                            ? Regex.Replace((string)value!, @"\([A-Za-z]+\)", string.Empty)
                            : (string)value!;
                        string? qualifiedItemID = null;

                        if (!schema.ItemType.Equals(ItemType.Qualified))
                        {
                            qualifiedItemID = schema.ItemType switch
                            {
                                ItemType.Object => $"(O){itemID}",
                                ItemType.BigCraftable => $"(BC){itemID}",
                                ItemType.Boots => $"(B){itemID}",
                                ItemType.Furniture => $"(F){itemID}",
                                ItemType.Hat => $"(H){itemID}",
                                ItemType.Mannequin => $"(M){itemID}",
                                ItemType.Pants => $"(P){itemID}",
                                ItemType.Shirt => $"(S){itemID}",
                                ItemType.Tool => $"(T){itemID}",
                                ItemType.Trinket => $"(TR){itemID}",
                                ItemType.Wallpaper => $"(WP){itemID}",
                                ItemType.Flooring => $"(FL){itemID}",
                                ItemType.Weapon => $"(W){itemID}",
                                _ => itemID,
                            };
                        }

                        if (!ItemRegistry.Exists(qualifiedItemID is null ? itemID : qualifiedItemID))
                        {
                            item = ItemByName((ItemType)schema.ItemType, itemID);

                            if (item is null)
                            {
                                throw new FieldItemNotFoundException();
                            }
                        }
                        else
                        {
                            item = ItemRegistry.GetMetadata(qualifiedItemID is null ? itemID : qualifiedItemID).CreateItem();
                        }

                        modelTree.Debug(
                            I18n.Debug_Field_ItemIdQualification(
                                Path,
                                (string)value!,
                                item.QualifiedItemId,
                                item.Name,
                                schema.ItemType.Equals(ItemType.Qualified)
                                    ? item.QualifiedItemId
                                    : item.ItemId
                            )
                        );

                        value = schema.ItemType.Equals(ItemType.Qualified)
                            ? item.QualifiedItemId
                            : item.ItemId;
                    }

                    if (schema.IllegalCharacters is not null)
                    {
                        foreach (char c in schema.IllegalCharacters)
                        {
                            if (((string)value!).Contains(c))
                            {
                                throw new FieldIllegalCharactersException(c);
                            }
                        }
                    }

                    _value = value!;
                    return;
                }
                else
                {
                    _value = schema.DefaultValue is not null
                        ? schema.DefaultValue
                        : string.Empty;

                    return;
                }
            }

            if (type.Equals(typeof(int)))
            {
                if (!schema.IsPrototype)
                {
                    _value = value!;

                    if (schema.MinimumValue is not null)
                    {
                        if ((int)_value < schema.MinimumValue)
                        {
                            throw new FieldValueTooSmallException();
                        }
                    }

                    if (schema.MaximumValue is not null)
                    {
                        if ((int)_value > schema.MaximumValue)
                        {
                            throw new FieldValueTooLargeException();
                        }
                    }

                    return;
                }
                else
                {
                    _value = schema.DefaultValue is not null
                        ? schema.DefaultValue
                        : 0;

                    return;
                }
            }

            if (type.Equals(typeof(bool)))
            {
                if (!schema.IsPrototype)
                {
                    _value = value!;

                    return;
                }
                else
                {
                    _value = schema.DefaultValue is not null
                        ? schema.DefaultValue
                        : false;

                    return;
                }
            }

            if (type.IsEnum)
            {
                if (!schema.IsPrototype)
                {
                    try
                    {
                        _value = Enum.Parse(type, (string)value!, ignoreCase: true);
                    }
                    catch (Exception)
                    {
                        throw new FieldInvalidValueException();
                    }

                    return;
                }
                else
                {
                    _value = schema.DefaultValue is not null
                        ? schema.DefaultValue
                        : NullEnum.Null;

                    return;
                }
            }

            throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, type.Name);
        }

        /// <summary>
        /// Generates a JSON document describing the field's runtime
        /// configuration.
        /// </summary>
        /// <returns><inheritdoc/></returns>
        public JsonObject GenerateRuntimeJson() => ToJson(asRuntime: true);

        /// <summary>
        /// Generates a JSON document describing the member's configuration schema.
        /// </summary>
        /// <returns><inheritdoc/></returns>
        public JsonObject GenerateSchemaJson() => ToJson(asRuntime: false);

        /// <summary>
        /// Marks this field as patched.
        /// </summary>
        public void Patched() => _isPatched = true;

        /// <summary>
        /// Validates that the properties defined in the field's
        /// <see cref="Schema"/> are compatible with its type.
        /// </summary>
        /// <param name="type"><inheritdoc cref="Type" path="/summary"/></param>
        /// <param name="schema"><inheritdoc cref="Schema" path="/summary"/></param>
        /// <exception cref="InternalFieldIllegalPropertyException"></exception>
        private void ValidateSchema(Type type, Schema schema)
        {
            if (schema.DefaultValue is not null && schema.IsRequired)
            {
                throw new InternalFieldIllegalDefaultValueException(Criticality.ModBreaking, nameof(Schema.DefaultValue), nameof(Schema.IsRequired));
            }

            if (schema.DefaultValue is null && !schema.IsRequired)
            {
                throw new InternalFieldDefaultValueRequiredException(Criticality.ModBreaking, nameof(Schema.DefaultValue), nameof(Schema.IsRequired));
            }

            if (schema.DefaultValue is not null && !schema.IsRequired)
            {
                if (!type.Equals(schema.DefaultValue.GetType()))
                {
                    if (!schema.DefaultValue.GetType().Equals(typeof(NullDefaultValue)))
                    {
                        throw new InternalFieldDefaultValueTypeMismatchException(
                            Criticality.ModBreaking,
                            nameof(type),
                            nameof(schema.DefaultValue),
                            schema.DefaultValue.GetType().ToString()
                        );
                    }
                }
            }

            if (schema.IsFile && !type.Equals(typeof(string)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.IsFile));
            }

            if (schema.IsAudioCue && !type.Equals(typeof(string)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.IsAudioCue));
            }

            if (schema.ItemType is not null && !type.Equals(typeof(string)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.ItemType));
            }

            List<bool> mutexProperties = new()
            {
                schema.IsFile,
                schema.IsAudioCue,
                schema.ItemType is not null
            };

            int mutexPropertyCount = 0;

            foreach (bool property in mutexProperties)
            {
                if (property)
                {
                    mutexPropertyCount++;
                }
            }

            if (mutexPropertyCount > 1)
            {
                throw new InternalFieldMutexPropertyException(
                    Criticality.ModBreaking,
                    string.Join(
                        ", ",
                        new List<string>()
                        {
                            nameof(Schema.IsFile),
                            nameof(Schema.IsAudioCue),
                            nameof(Schema.ItemType)
                        }
                    )
                );
            }

            if (schema.IllegalCharacters is not null && !type.Equals(typeof(string)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.IllegalCharacters));
            }

            if (schema.ValidChoices is not null && !type.IsEnum)
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.ValidChoices));
            }

            if (schema.ValidChoices is null && type.IsEnum)
            {
                throw new InternalFieldRequiredPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.ValidChoices));
            }

            if (schema.MinimumValue is not null && !type.Equals(typeof(int)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.MinimumValue));
            }

            if (schema.MaximumValue is not null && !type.Equals(typeof(int)))
            {
                throw new InternalFieldIllegalPropertyException(Criticality.ModBreaking, type.Name, nameof(Schema.MaximumValue));
            }
        }

        // TODO: eliminate this method, have caller use GenerateDescription()
        // instead (or cast value). Move this logic to caller.
        /// <summary>
        /// Converts the field to a JSON document.
        /// </summary>
        /// <param name="asRuntime">Whether to generate a document containing
        /// runtime values, if <c>true</c>, or a document containing
        /// configuration schema descriptions, if <c>false</c>.</param>
        /// <returns>JSON document.</returns>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        private JsonObject ToJson(bool asRuntime)
        {
            JsonObject? document = null;

            if (_type.Equals(typeof(string)))
            {
                document = new()
                {
                    [_key] = asRuntime
                        ? (string)_value
                        : GenerateDescription()
                };
            }

            if (_type.Equals(typeof(int)))
            {
                document = new()
                {
                    [_key] = asRuntime
                        ? (int)_value
                        : GenerateDescription()
                };
            }

            if (_type.Equals(typeof(bool)))
            {
                document = new()
                {
                    [_key] = asRuntime
                        ? (bool)_value
                        : GenerateDescription()
                };
            }

            if (_type.IsEnum)
            {
                document = new()
                {
                    [_key] = asRuntime
                        ? _value.ToString()
                        : GenerateDescription()
                };
            }

            return document is null
                ? throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, _type.Name)
                : document;
        }

        /// <summary>
        /// Generates a Field's configuration schema description.
        /// </summary>
        /// <returns>Configuration schema description.</returns>
        private string GenerateDescription()
        {
            List<string> description = new();
            StringBuilder introSentence = new();

            if (_schema.IsRequired)
            {
                introSentence.Append($"{I18n.DocGen_Required()} ");
            }
            else
            {
                introSentence.Append($"{I18n.DocGen_Optional()} ");
            }

            introSentence.Append($"{PrettyType(_type)}");

            if (_schema.IsFile)
            {
                introSentence.Append($", {I18n.DocGen_IsFile()}.");
            }
            else if (_schema.IsAudioCue)
            {
                introSentence.Append($", {I18n.DocGen_IsAudioCue()}.");
            }
            else if (_schema.ItemType is not null)
            {
                introSentence.Append($", {I18n.DocGen_ItemType(_schema.ItemType)}.");
            }
            else
            {
                introSentence.Append('.');
            }

            description.Add(introSentence.ToString());

            if (_schema.DocKey is not null)
            {
                description.Add(_fieldManager.DocKey(_schema.DocKey));
            }

            if (_schema.MutexKey is not null)
            {
                List<string> mutexFields = new();

                foreach (KeyValuePair<string, Field> field in _fieldManager.Fields)
                {
                    if (field.Value.Equals(this))
                    {
                        continue;
                    }

                    if (field.Value.Schema.MutexKey is null)
                    {
                        continue;
                    }

                    if (field.Value.Schema.MutexKey.Equals(_schema.MutexKey))
                    {
                        mutexFields.Add(field.Key);
                    }
                }

                description.Add(I18n.DocGen_Field_MutexKey(string.Join(", ", mutexFields)));
            }

            if (!_schema.IsRequired)
            {
                if (!_schema.DefaultValue!.GetType().Equals(typeof(NullDefaultValue)))
                {
                    if (_type.Equals(typeof(string)) || _type.IsEnum)
                    {
                        description.Add(I18n.DocGen_DefaultValue($"'{_schema.DefaultValue}'"));
                    }
                    else if (_type.Equals(typeof(bool)))
                    {
                        description.Add(I18n.DocGen_DefaultValue(_schema.DefaultValue!.ToString()!.ToLower()));
                    }
                    else
                    {
                        description.Add(I18n.DocGen_DefaultValue(_schema.DefaultValue!.ToString()));
                    }
                }
            }

            if (_schema.IllegalCharacters is not null)
            {
                description.Add(I18n.DocGen_IllegalCharacters(_schema.IllegalCharacters));
            }

            if (_schema.ValidChoices is not null)
            {
                description.Add(I18n.DocGen_ValidChoices(ValidChoices.PrettyPrint(_schema.ValidChoices)));

                if (ValidChoices.DocKey(_schema.ValidChoices) is not null)
                {
                    description.Add(_fieldManager.DocKey(ValidChoices.DocKey(_schema.ValidChoices)));
                }
            }

            if (_schema.MinimumValue is not null && _schema.MaximumValue is not null)
            {
                description.Add(I18n.DocGen_MinimumValueMaximumValue(_schema.MinimumValue, _schema.MaximumValue));
            }
            else
            {
                if (_schema.MinimumValue is not null)
                {
                    description.Add(I18n.DocGen_MinimumValue(_schema.MinimumValue));
                }

                if (_schema.MaximumValue is not null)
                {
                    description.Add(I18n.DocGen_MaximumValue(_schema.MaximumValue));
                }
            }

            return string.Join(' ', description);
        }

        /// <summary>
        /// Attempts to return an <see cref="Item"/> based on its name.
        /// </summary>
        /// <remarks>
        /// <para>I am not proud of this for a number of reasons, all of which
        /// are dictated by game design constraints.</para>
        /// <para>This is problematic for many types of items since many items
        /// have duplicate names and some types of items only expose translated
        /// names. This will return the first match in the data.</para>
        /// <para>Does not support wallpaper and flooring since none of these
        /// have names.</para>
        /// </remarks>
        /// <param name="itemType">The expected <see cref="ItemType"/>.</param>
        /// <param name="itemName">The potential name of this item.</param>
        /// <returns>The <see cref="Item"/>, or <c>null</c> if it cannot be
        /// found.</returns>
        private Item? ItemByName(ItemType itemType, string itemName)
        {
            Item? item = null;
            int matchCount;

            if (itemType.Equals(ItemType.Object) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, ObjectData> objectData in Game1.objectData)
                {
                    if (objectData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(O){objectData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.BigCraftable) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, BigCraftableData> bigCraftableData in Game1.bigCraftableData)
                {
                    if (bigCraftableData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(BC){bigCraftableData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Furniture) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, string> furnitureData in DataLoader.Furniture(Game1.content))
                {
                    if (furnitureData.Value.StartsWith(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(F){furnitureData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Weapon) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, WeaponData> weaponData in Game1.weaponData)
                {
                    if (weaponData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(W){weaponData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Boots) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, string> bootsData in DataLoader.Boots(Game1.content))
                {
                    if (bootsData.Value.StartsWith(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(B){bootsData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Hat) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, string> hatsData in DataLoader.Hats(Game1.content))
                {
                    if (hatsData.Value.StartsWith(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(H){hatsData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Mannequin) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, MannequinData> mannequinData in DataLoader.Mannequins(Game1.content))
                {
                    if (mannequinData.Value.DisplayName.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(M){mannequinData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Pants) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, PantsData> pantsData in Game1.pantsData)
                {
                    if (pantsData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(P){pantsData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Shirt) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, ShirtData> shirtData in Game1.shirtData)
                {
                    if (shirtData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(S){shirtData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Tool) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, ToolData> toolData in Game1.toolData)
                {
                    if (toolData.Value.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(T){toolData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            if (itemType.Equals(ItemType.Mannequin) || itemType.Equals(ItemType.Qualified))
            {
                matchCount = 0;

                foreach (KeyValuePair<string, TrinketData> trinketData in DataLoader.Trinkets(Game1.content))
                {
                    if (trinketData.Value.DisplayName.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        item ??= ItemRegistry.Create($"(TR){trinketData.Key}");
                        matchCount++;
                    }
                }

                CheckForMultipleMatches(matchCount, itemName);

                if (item is not null)
                {
                    return item;
                }
            }

            return item;
        }

        /// <summary>
        /// Prints a warning message if multiple matches for an item name were
        /// found in <see cref="ItemByName"/>.
        /// </summary>
        /// <param name="matchCount"></param>
        /// <param name="itemName"></param>
        private void CheckForMultipleMatches(int matchCount, string itemName)
        {
            if (matchCount > 1)
            {
                _modelTree.Warn(
                  I18n.Warning_Field_ItemNameAmbiguous(
                    Path,
                    itemName
                  )
                );
            }
        }

        /// <summary>
        /// Converts a type to a simple type name that can be interpreted by a
        /// user.
        /// </summary>
        /// <param name="type">The type of which to produce the name.</param>
        /// <param name="withArticle">Whether to include an indefinite
        /// article before the type name.</param>
        /// <returns>Type name.</returns>
        /// <exception cref="InternalFieldIllegalTypeException"></exception>
        public static string PrettyType(Type type, bool withArticle = false)
        {
            return type.Equals(typeof(string)) || type.IsEnum
                ? withArticle ? I18n.Strings_Type_WithArticle_String() : I18n.Strings_Type_String()
                : type.Equals(typeof(int))
                    ? withArticle ? I18n.Strings_Type_WithArticle_Int() : I18n.Strings_Type_Int()
                    : type.Equals(typeof(bool))
                        ? withArticle ? I18n.Strings_Type_WithArticle_Bool() : I18n.Strings_Type_Bool()
                        : throw new InternalFieldIllegalTypeException(Criticality.ModBreaking, type.Name);
        }
    }
}
