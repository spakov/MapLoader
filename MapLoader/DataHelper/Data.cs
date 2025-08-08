using MapLoader.DataHelper.Exceptions;
using MapLoader.Exceptions;
using MapLoader.Fields;
using MapLoader.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MapLoader.DataHelper
{
    /// <summary>
    /// <c>Data</c> object, which allows referencing models and fields
    /// from the <see cref="ModelDictionary"/> and <see
    /// cref="FieldDictionary"/> by a hierarchical path of keys.
    /// </summary>
    /// <remarks>
    /// <para>Each Data object has its own path in the hierarchy.
    /// <see cref="IfHas"/>, <see cref="Children(string?)"/>,
    /// <see cref="Children(string)"/>, <see cref="Descendants()"/>, and
    /// <see cref="Descendants(string)"/> are used to return new Data objects
    /// lower in the hierarchy.</para>
    /// <para>Paths can be relative to the current object's path or
    /// absolute.</para>
    /// </remarks>
    internal class Data : IEnumerable
    {
        /// <summary>
        /// Path separator character.
        /// </summary>
        public const char PathSeparator = '.';

        private readonly ModelDictionary _models;
        private readonly FieldDictionary _fields;
        private readonly Data? _prototypeData;

        private readonly string _path;

        /// <summary>
        /// Number of members in <see cref="Data"/> object.
        /// </summary>
        public int Count => _models.Count + _fields.Count;

        /// <summary>
        /// <see cref="Data"/> object's path.
        /// </summary>
        public string Path => _path;

        /// <summary>
        /// Initializes a new <see cref="Data"/> object based on the <see
        /// cref="Model"/>s and <see cref="Field"/>s held within a <see
        /// cref="ModelTree"/>.
        /// </summary>
        /// <param name="modelTree">The <see cref="ModelTree"/> at which to
        /// begin populating <see cref="Data"/> members.</param>
        /// <param name="prototypeData">The mod's prototype <see cref="Data"/>
        /// object.</param>
        /// <exception cref="InternalDataPathCollisionException"></exception>
        public Data(ModelTree modelTree, Data? prototypeData = null)
        {
            _models = ModelManager.AllModels(modelTree);
            _fields = FieldManager.AllFields(_models);
            _prototypeData = prototypeData;
            _path = PathSeparator.ToString();

            HashSet<string> keys = new();

            foreach (KeyValuePair<string, Model> model in _models)
            {
                if (!keys.Add(model.Key))
                {
                    throw new InternalDataPathCollisionException(Criticality.ModBreaking, model.Key);
                }
            }

            foreach (KeyValuePair<string, Field> field in _fields)
            {
                if (!keys.Add(field.Key))
                {
                    throw new InternalDataPathCollisionException(Criticality.ModBreaking, field.Key);
                }
            }
        }

        /// <summary>
        /// Initializes an empty <see cref="Data"/> object.
        /// </summary>
        /// <remarks>Useful to return a <see cref="Data"/> object when children
        /// are requested but there are none.</remarks>
        /// <param name="path">The path to assign to the <see cref="Data"/>
        /// object.</param>
        /// <param name="prototypeData"><inheritdoc
        /// cref="Data(ModelTree, Data?)"
        /// path="/param[@name='prototypeData']"/></param>
        private Data(string path, Data? prototypeData = null)
        {
            _models = new();
            _fields = new();
            _path = path;
            _prototypeData = prototypeData;
        }

        /// <summary>
        /// Initializes a <see cref="Data"/> object based on the
        /// <see cref="Model"/>s and <see cref="Field"/>s held within a
        /// <see cref="ModelTree"/>, also setting its path.
        /// </summary>
        /// <remarks>Useful for descending into the a <see cref="Model"/> or
        /// <see cref="Field"/> in the <see cref="Data"/> object.</remarks>
        /// <param name="modelTree"><inheritdoc cref="Data(ModelTree, Data?)"
        /// path="/param[@name='modelTree']"/></param>
        /// <param name="path"><inheritdoc cref="Data(string, Data?)"
        /// path="/param[@name='path']"/></param>
        /// <param name="prototypeData"><inheritdoc
        /// cref="Data(ModelTree, Data?)"
        /// path="/param[@name='prototypeData']"/></param>
        private Data(ModelTree modelTree, string path, Data? prototypeData = null)
        {
            _models = ModelManager.AllModels(modelTree);
            _fields = FieldManager.AllFields(_models);
            _path = path;
            _prototypeData = prototypeData;
        }

        /// <summary>
        /// Initializes a <see cref="Data"/> object with a specific set of
        /// <see cref="Model"/>s and <see cref="Field"/>s at a specified path.
        /// </summary>
        /// <remarks>Useful for descending into a path.</remarks>
        /// <param name="models"><see cref="Model"/>s to present in the
        /// <see cref="Data"/> object.</param>
        /// <param name="fields"><see cref="Field"/>s to present in the
        /// <see cref="Data"/> object.</param>
        /// <param name="path"><inheritdoc cref="Data(string, Data?)"
        /// path="/param[@name='path']"/></param>
        /// <param name="prototypeData"><inheritdoc
        /// cref="Data(ModelTree, Data?)"
        /// path="/param[@name='prototypeData']"/></param>
        private Data(ModelDictionary models, FieldDictionary fields, string path, Data? prototypeData = null)
        {
            _models = models;
            _fields = fields;
            _path = path;
            _prototypeData = prototypeData;
        }

        /// <summary>
        /// Whether or not the <see cref="Data"/> object contains a member at
        /// the specified path.
        /// </summary>
        /// <param name="path">The path to check for.</param>
        /// <returns>Whether the <see cref="Data"/> object contains a member at
        /// the specified path.</returns>
        public bool Has(string? path)
        {
            string canonicalPath = path is not null
                ? CanonicalizePath(_path, path)
                : _path;

            return _models.ContainsKey(canonicalPath) || _fields.ContainsKey(canonicalPath);
        }

        /// <summary>
        /// Invokes an <see cref="Action{T}"/> if the <see cref="Data"/> object
        /// contains a member at the specified path, doing so from a <see
        /// cref="Data"/> object initialized with that path.
        /// </summary>
        /// <remarks>
        /// For example:
        /// <code>data.IfHas(".Farm.Buildings", buildings => {
        ///     buildings.IfHas("Farmhouse", farmhouse => {
        ///         // do stuff with farmhouse
        ///     });
        /// });</code>
        /// </remarks>
        /// <param name="path"><inheritdoc cref="Has"
        /// path="/param[@name='path']"/></param>
        /// <param name="action">The action to execute.</param>
        /// <param name="patched">If the path exists, whether to mark the
        /// member of which we are returning a <see cref="Data"/> object as
        /// patched.</param>
        public void IfHas(string? path, Action<Data> action, bool patched = false)
        {
            string canonicalPath = path is not null
                ? CanonicalizePath(_path, path)
                : _path;

            if (Has(canonicalPath))
            {
                Data selectedPath = Delve(canonicalPath);
                action(selectedPath);

                if (patched)
                {
                    selectedPath.Patched();
                }
            }
        }

        /// <summary>
        /// Returns a value, optionally with the specified path, from the
        /// <see cref="Data"/> object.
        /// </summary>
        /// <remarks>
        /// <para>Supports casting between the four types used by the mod:
        /// <see cref="string"/>, <see cref="int"/>, <see cref="bool"/>, and
        /// <see cref="Enum"/>.</para>
        /// <para>Returns <see cref="Fields.Schema.DefaultValue"/> if a Field
        /// with the specified <paramref name="path"/> does not exist.</para>
        /// </remarks>
        /// <typeparam name="T">Type of value to return.</typeparam>
        /// <param name="path">The path of the value to return.</param>
        /// <param name="patched">Whether to mark the Field of which we are
        /// returning a value as patched.</param>
        /// <returns>The requested value.</returns>
        /// <exception cref="InternalDataNotFoundException"></exception>
        /// <exception cref="InternalDataInvalidCastException"></exception>
        public T As<T>(string? path = null, bool patched = false)
        {
            string canonicalPath = path is not null
                ? CanonicalizePath(_path, path)
                : _path;

            // Handle strings, which must mean we're requesting a Field
            if (typeof(T).Equals(typeof(string)))
            {
                if (_fields.ContainsKey(canonicalPath))
                {
                    // string Fields are easy
                    if (_fields[canonicalPath].Type.Equals(typeof(string)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)_fields[canonicalPath].Value;
                    }

                    // int Fields are easy
                    if (_fields[canonicalPath].Type.Equals(typeof(int)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)(object)_fields[canonicalPath].Value.ToString()!;
                    }

                    // bool Fields are a little tricky (the default conversion
                    // uses uppercase first letters)
                    if (_fields[canonicalPath].Type.Equals(typeof(bool)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (bool)_fields[canonicalPath].Value
                            ? (T)(object)"true"
                            : (T)(object)"false";
                    }

                    // Enum Fields are easy
                    if (_fields[canonicalPath].Type.IsEnum)
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)(object)_fields[canonicalPath].Value.ToString()!;
                    }

                    // We can safely cast any type of Field to a string
                    if (patched)
                    {
                        _fields[canonicalPath].Patched();
                    }

                    return (T)(object)_fields[canonicalPath].Value.ToString()!;
                }
                else
                {
                    return _prototypeData is null
                        ? throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath)
                        : _prototypeData.Has(canonicalPath)
                            ? _prototypeData.As<T>(canonicalPath)
                            : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
                }
            }

            // Handle ints, which must mean we're requesting a Field
            if (typeof(T).Equals(typeof(int)))
            {
                if (_fields.ContainsKey(canonicalPath))
                {
                    // string Fields are the trickiest
                    if (_fields[canonicalPath].Type.Equals(typeof(string)))
                    {
                        if (int.TryParse((string)_fields[canonicalPath].Value, out int value))
                        {
                            if (patched)
                            {
                                _fields[canonicalPath].Patched();
                            }

                            return (T)(object)value;
                        }
                        else
                        {
                            throw new InternalDataInvalidCastException(Criticality.ModBreaking, _fields[canonicalPath].Type.Name, typeof(T).Name);
                        }
                    }

                    // int Fields are easy
                    if (_fields[canonicalPath].Type.Equals(typeof(int)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)_fields[canonicalPath].Value;
                    }

                    // bool Fields are a little tricky
                    if (_fields[canonicalPath].Type.Equals(typeof(bool)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (bool)_fields[canonicalPath].Value
                            ? (T)(object)1
                            : (T)(object)0;
                    }

                    // Enum Fields are easy
                    if (_fields[canonicalPath].Type.IsEnum)
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)_fields[canonicalPath].Value;
                    }

                    // No idea how to cast this appropriately
                    throw new InternalDataInvalidCastException(Criticality.ModBreaking, _fields[canonicalPath].Type.Name, typeof(T).Name);
                }
                else
                {
                    return _prototypeData is null
                        ? throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath)
                        : _prototypeData.Has(canonicalPath)
                            ? _prototypeData.As<T>(canonicalPath)
                            : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
                }
            }

            // Handle bools, which must mean we're requesting a Field
            if (typeof(T).Equals(typeof(bool)))
            {
                if (_fields.ContainsKey(canonicalPath))
                {
                    // string Fields are the trickiest
                    if (_fields[canonicalPath].Type.Equals(typeof(string)))
                    {
                        if (bool.TryParse((string)_fields[canonicalPath].Value, out bool value))
                        {
                            if (patched)
                            {
                                _fields[canonicalPath].Patched();
                            }

                            return (T)(object)value;
                        }
                        else
                        {
                            throw new InternalDataInvalidCastException(Criticality.ModBreaking, _fields[canonicalPath].Type.Name, typeof(T).Name);
                        }
                    }

                    // int Fields are a little tricky
                    if (_fields[canonicalPath].Type.Equals(typeof(int)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)(object)((int)_fields[canonicalPath].Value != 0);
                    }

                    // bool Fields are easy
                    if (_fields[canonicalPath].Type.Equals(typeof(bool)))
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)_fields[canonicalPath].Value;
                    }

                    // No idea how to cast this appropriately
                    throw new InternalDataInvalidCastException(Criticality.ModBreaking, _fields[canonicalPath].Type.Name, typeof(T).Name);
                }
                else
                {
                    return _prototypeData is null
                        ? throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath)
                        : _prototypeData.Has(canonicalPath)
                            ? _prototypeData.As<T>(canonicalPath)
                            : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
                }
            }

            // Handle Enums, which must mean we're requesting a Field
            if (typeof(T).IsEnum)
            {
                if (_fields.ContainsKey(canonicalPath))
                {
                    // Enum Fields are easy
                    if (_fields[canonicalPath].Type.IsEnum)
                    {
                        if (patched)
                        {
                            _fields[canonicalPath].Patched();
                        }

                        return (T)_fields[canonicalPath].Value;
                    }

                    // No idea how to cast this appropriately
                    throw new InternalDataInvalidCastException(Criticality.ModBreaking, _fields[canonicalPath].Type.Name, typeof(T).Name);
                }
                else
                {
                    return _prototypeData is null
                        ? throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath)
                        : _prototypeData.Has(canonicalPath)
                            ? _prototypeData.As<T>(canonicalPath)
                            : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
                }
            }

            // Handle Models
            if (typeof(T).Equals(typeof(Model)) || typeof(T).IsSubclassOf(typeof(Model)))
            {
                return _models.ContainsKey(canonicalPath)
                    ? (T)_models[canonicalPath].Value
                    : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
            }

            // Handle Fields
            if (typeof(T).Equals(typeof(Field)))
            {
                return _fields.ContainsKey(canonicalPath)
                    ? (T)(object)_fields[canonicalPath]
                    : throw new InternalDataNotFoundException(Criticality.ModBreaking, canonicalPath);
            }

            // No idea how to cast this appropriately
            throw new InternalDataInvalidCastException(Criticality.ModBreaking, typeof(T).Name);
        }

        /// <summary>
        /// Returns a value with the specified path from the <see cref="Data"/>
        /// object, using a default value if the path does not refer to a
        /// member.
        /// </summary>
        /// <remarks>Useful for overriding <see
        /// cref="Fields.Schema.DefaultValue"/>.</remarks>
        /// <typeparam name="T"><inheritdoc
        /// cref="As{T}(string?, bool)"
        /// path="/typeparam[@name='T']"/></typeparam>
        /// <param name="defaultValue">The default value to use.</param>
        /// <param name="path"><inheritdoc
        /// cref="As{T}(string?, bool)" path="/param[@name='path']"/></param>
        /// <param name="patched"><inheritdoc
        /// cref="As{T}(string?, bool)"
        /// path="/param[@name='patched']"/></param>
        /// <returns>The value, if found, or the default, if not.</returns>
        public T? Default<T>(T? defaultValue, string? path = null, bool patched = false) => Has(path) ? As<T>(path, patched) : defaultValue;

        /// <summary>
        /// Whether the <see cref="Data"/> object's <see cref="Field"/>
        /// children have been patched into the game.
        /// </summary>
        /// <returns>Whether or not the <see cref="Data"/> object is
        /// patched.</returns>
        /// <exception cref="InternalDataInvalidPatchException"></exception>
        public bool IsPatched()
        {
            return _fields.ContainsKey(_path)
                ? _fields[_path].IsPatched
                : _models.ContainsKey(_path)
                    ? _models[_path].ModelTree.IsPatched
                    : throw new InternalDataInvalidPatchException(Criticality.ModBreaking);
        }

        /// <summary>
        /// Returns a new <see cref="Data"/> object populated with the direct
        /// children members of the specified path.
        /// </summary>
        /// <param name="path">The path of which to return children.</param>
        /// <returns>A new <see cref="Data"/> object.</returns>
        public Data Children(string? path = null)
        {
            if (path is null)
            {
                return GetDescendants(childrenOnly: true);
            }
            else
            {
                try
                {
                    return Delve(CanonicalizePath(_path, path)).GetDescendants(childrenOnly: true);
                }
                catch (InternalDataNotFoundException)
                {
                    return new(path, _prototypeData);
                }
            }
        }

        /// <summary>
        /// Returns a new <see cref="Data"/> object populated with the current
        /// object's descendent members.
        /// </summary>
        /// <returns><inheritdoc cref="Children(string?)"/></returns>
        public Data Descendants() => GetDescendants();

        /// <summary>
        /// Returns a new <see cref="Data"/> object populated with the
        /// descendent members of the specified path.
        /// </summary>
        /// <param name="path">The path of which to return descendents.</param>
        /// <returns><inheritdoc cref="Children(string?)"/></returns>
        public Data Descendants(string? path = null)
        {
            if (path is null)
            {
                return GetDescendants();
            }
            else
            {
                try
                {
                    return Delve(CanonicalizePath(_path, path)).GetDescendants();
                }
                catch (InternalDataNotFoundException)
                {
                    return new(path, _prototypeData);
                }
            }
        }

        /// <summary>
        /// Returns a <see cref="Data"/> object populated with members of the
        /// specified path.
        /// </summary>
        /// <remarks>Returns this <see cref="Data"/> if the path requested is
        /// the same as the current <see cref="Data"/>'s path.</remarks>
        /// <remarks>Returns an empty <see cref="Data"/> object if the path
        /// does not exist.</remarks>
        /// <param name="path"><inheritdoc cref="Data(string, Data?)"
        /// path="/param[@name='path']"/></param>
        /// <returns><inheritdoc cref="Children(string?)"/></returns>
        private Data Delve(string path)
        {
            if (path.Equals(_path))
            {
                return this;
            }

            string canonicalPath = CanonicalizePath(_path, path);

            return _models.ContainsKey(canonicalPath)
                ? new(_models[canonicalPath].ModelTree, canonicalPath, _prototypeData)
                : _fields.ContainsKey(canonicalPath)
                    ? new(_fields[canonicalPath].ModelTree, canonicalPath, _prototypeData)
                    : new(canonicalPath, _prototypeData);
        }

        /// <summary>
        /// Returns a new <see cref="Data"/> object populated with its child
        /// members or descendants.
        /// </summary>
        /// <param name="childrenOnly">If true, include direct children only,
        /// or descendants if false.</param>
        /// <returns><inheritdoc cref="Children(string?)"/></returns>
        private Data GetDescendants(bool childrenOnly = false)
        {
            // Handle case in which this is an empty Data object
            if (Count == 0)
            {
                return this;
            }

            // Handle case in which we we are inside a field
            if (_fields.ContainsKey(_path))
            {
                return new(_path, _prototypeData);
            }

            ModelTree root = _models[_path].ModelTree;
            ModelDictionary rootModels = ModelManager.AllModels(root);
            ModelDictionary childModels = new();
            FieldDictionary childFields = new();

            foreach (KeyValuePair<string, Model> model in rootModels)
            {
                if (model.Value.Path.StartsWith(root.Path))
                {
                    if (childrenOnly)
                    {
                        if (PathDepth(model.Value.Path).Equals(PathDepth(root.Path) + 1))
                        {
                            childModels.Add(model.Key, model.Value);
                        }
                    }
                    else
                    {
                        childModels.Add(model.Key, model.Value);
                    }
                }
            }

            foreach (KeyValuePair<string, Field> field in FieldManager.AllFields(rootModels))
            {
                if (field.Value.Path.StartsWith(root.Path))
                {
                    if (childrenOnly)
                    {
                        if (PathDepth(field.Value.Path).Equals(PathDepth(root.Path) + 1))
                        {
                            childFields.Add(field.Key, field.Value);
                        }
                    }
                    else
                    {
                        childFields.Add(field.Key, field.Value);
                    }
                }
            }

            return new(childModels, childFields, root.Path, _prototypeData);
        }

        /// <summary>
        /// Marks the <see cref="Data"/> object's <see cref="Field"/> as
        /// patched.
        /// </summary>
        /// <exception cref="InternalDataInvalidPatchException"></exception>
        private void Patched()
        {
            if (_fields.ContainsKey(_path))
            {
                _fields[_path].Patched();
                return;
            }

            throw new InternalDataInvalidPatchException(Criticality.ModBreaking);
        }

        /// <summary>
        /// Returns a canonicalized path, which is a properly formatted
        /// conversion of a relative path to an absolute path.
        /// </summary>
        /// <remarks>For prototype <see cref="Data"/> object, replaces list
        /// indices with <see cref="ModelTree.ListItem"/>.</remarks>
        /// <param name="basePath">The current path to canonicalize to.</param>
        /// <param name="path">The path to canonicalize.</param>
        /// <returns>The canonicalized path.</returns>
        private string CanonicalizePath(string basePath, string path)
        {
            return _prototypeData is not null
                ? path.StartsWith(PathSeparator)
                    ? path
                    : basePath.Equals(PathSeparator.ToString())
                        ? $"{PathSeparator}{path}"
                        : $"{basePath}{PathSeparator}{path}"
                : Regex.Replace(
                    path.StartsWith(PathSeparator)
                        ? path
                        : basePath.Equals(PathSeparator.ToString())
                            ? $"{PathSeparator}{path}"
                            : $"{basePath}{PathSeparator}{path}",
                    @"\.[0-9][0-9][0-9]",
                    $@".{ModelTree.ListItem}"
                );
        }

        /// <summary>
        /// Returns the depth of the specified path from the root.
        /// </summary>
        /// <param name="path">The path to return the depth of.</param>
        /// <returns>The path depth.</returns>
        private static int PathDepth(string path)
        {
            int count = 0;

            // Special case: root
            if (path.Equals(PathSeparator.ToString()))
            {
                return count;
            }

            foreach (char c in path)
            {
                if (c.Equals(PathSeparator))
                {
                    count++;
                }
            }

            return count;
        }

        IEnumerator IEnumerable.GetEnumerator() => new DataEnumerator(this);

        /// <summary>
        /// Implements <see cref="IEnumerator"/>, allowing <see cref="Data"/>
        /// to implement <see cref="IEnumerable"/>.
        /// </summary>
        internal class DataEnumerator : IEnumerator
        {
            private readonly SortedDictionary<string, Data> _members;
            private readonly List<string> _memberKeys;

            int _index;

            /// <summary>
            /// Initializes the enumerator.
            /// </summary>
            /// <param name="data">The <see cref="Data"/> of which to enable
            /// enumeration.</param>
            public DataEnumerator(Data data)
            {
                _members = new();

                foreach (KeyValuePair<string, Model> model in data._models)
                {
                    _members.Add(model.Key, new(model.Value.ModelTree, model.Key, data._prototypeData));
                }

                foreach (KeyValuePair<string, Field> field in data._fields)
                {
                    _members.Add(field.Key, new(field.Value.ModelTree, field.Key, data._prototypeData));
                }

                _memberKeys = _members.Keys.ToList();

                Reset();
            }

            public bool MoveNext() => ++_index < _memberKeys.Count;

            public void Reset() => _index = -1;

            public object Current
            {
                get
                {
                    try
                    {
                        return _members[_memberKeys[_index]];
                    }
                    catch (IndexOutOfRangeException)
                    {
                        throw new InvalidOperationException();
                    }
                }
            }
        }
    }
}
