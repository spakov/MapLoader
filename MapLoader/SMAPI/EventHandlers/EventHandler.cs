using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.ContentPacks;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace MapLoader.SMAPI.EventHandlers
{
    /// <summary>
    /// Handles SMAPI events.
    /// </summary>
    internal abstract class EventHandler
    {
        private readonly ContentPack _contentPack;
        private readonly Criticality _criticality;

        /// <summary>
        /// This event handler's <see cref="ContentPacks.ContentPack"/>.
        /// </summary>
        public ContentPack ContentPack => _contentPack;

        /// <summary>
        /// The <see cref="MapLoader.Exceptions.Criticality"/> of any <see
        /// cref="InternalException"/>s generated while handling events.
        /// </summary>
        public Criticality Criticality => _criticality;

        /// <summary>
        /// Convenience reference for the content pack's <see
        /// cref="DataHelper.Data"/> object.
        /// </summary>
        public Data Data => _contentPack.Data;

        /// <inheritdoc cref="ContentPack.Load"/>
        protected T Load<T>(string path) where T : notnull => ContentPack.Load<T>(path);

        /// <summary>
        /// Initializes a <see cref="EventHandler"/>.
        /// </summary>
        /// <param name="contentPack"><inheritdoc cref="ContentPack"
        /// path="/summary"/></param>
        /// <param name="criticality"><inheritdoc cref="Criticality"
        /// path="/summary"/></param>
        protected EventHandler(ContentPack contentPack, Criticality criticality)
        {
            _contentPack = contentPack;
            _criticality = criticality;
        }
    }

    /// <summary>
    /// Types of assets that can be patched.
    /// </summary>
    internal enum AssetPatchType
    {
        Dictionary,
        List,
        MapProperty
    }

    /// <summary>
    /// Adds extension methods to SMAPI <see cref="IAssetData"/> objects to
    /// simplify patching them.
    /// </summary>
    internal static class PatchHelper
    {
        /// <summary>
        /// Helper method to patch an asset.
        /// </summary>
        /// <remarks>Checks whether <paramref name="eventArgs"/> is <see
        /// cref="AssetRequestedEventArgs"/>, and if so, invokes <paramref
        /// name="patch"/> against them.</remarks>
        /// <param name="eventArgs">The event arguments.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="patch">The method to invoke.</param>
        /// <param name="callerMemberName">The method that invoked this
        /// method.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked this method.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked this method.</param>
        public static void Patch(this EventArgs eventArgs, ContentPack contentPack, Action<AssetRequestedEventArgs> patch, [CallerMemberName] string callerMemberName = "", [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0)
        {
            if (eventArgs is AssetRequestedEventArgs assetRequestedEventArgs)
            {
                patch(assetRequestedEventArgs);

                contentPack.Trace(
                    I18n.Debug_Patched(
                        assetRequestedEventArgs.NameWithoutLocale,
                        string.Empty,
                        callerMemberName,
                        Path.GetFileName(callerFilePath),
                        callerLineNumber
                    )
                );
            }
        }

        /// <summary>
        /// Helper method to patch an asset.
        /// </summary>
        /// <remarks>Determines the correct method to use for patching the
        /// asset and invokes it with the correct parameters.</remarks>
        /// <typeparam name="T">The type of value to work with.</typeparam>
        /// <param name="asset">The asset to patch.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="assetPatchType">The type as to which to infer this
        /// asset.</param>
        /// <param name="appendMode">
        /// <para>Whether to append to the asset's data or replace it.</para>
        /// <para>For dictionaries:
        /// <list type="bullet">
        /// <item>If <see cref="AppendMode.Append"/>, add a new entry if it
        /// does not already contain <paramref name="key"/>, or update the
        /// existing entry if it does.</item>
        /// <item>If <see cref="AppendMode.Replace"/>, only update an entry
        /// if it exists.</item>
        /// </list></para>
        /// <para>For lists:
        /// <list type="bullet">
        /// <item>If <see cref="AppendMode.Append"/>, add <paramref
        /// name="value"/>.</item>
        /// <item>If <see cref="AppendMode.Replace"/>, do nothing.</item>
        /// </list></para>
        /// <para>For map properties:
        /// <list type="bullet">
        /// <item>If <typeparamref name="T"/> is <see cref="bool"/>, set the
        /// map property to <c>T</c> if <paramref name="value"/> is <c>true</c>
        /// or ensure the map property does not exist if <paramref
        /// name="value"/> is <c>false</c> (<paramref name="appendMode"/> is
        /// ignored).</item>
        /// <item>If <typeparamref name="T"/> is <em>not</em> <see
        /// cref="bool"/>, if <see cref="AppendMode.Append"/>, append to the
        /// existing map property if it exists or set it if it does not.</item>
        /// <item>If <typeparamref name="T"/> is <em>not</em> <see
        /// cref="bool"/>, if <see cref="AppendMode.Replace"/>, overwrite the
        /// existing map property if it exists or set it if it does not.</item>
        /// </list></para>
        /// </param>
        /// <param name="key">The asset data key.</param>
        /// <param name="value">The <typeparamref name="T"/> value to
        /// set.</param>
        /// <param name="callerMemberName">The method that invoked this
        /// method.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked this method.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked this method.</param>
        public static void Patch<T>(this IAssetData asset, ContentPack contentPack, AssetPatchType assetPatchType, AppendMode appendMode, string key, T value, [CallerMemberName] string callerMemberName = "", [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0) where T : notnull
        {
            if (assetPatchType.Equals(AssetPatchType.Dictionary))
            {
                asset.PatchDictionaryEntry(contentPack, appendMode, key, value, callerMemberName, callerFilePath, callerLineNumber);
            }
            else if (assetPatchType.Equals(AssetPatchType.List))
            {
                asset.AddListItem(contentPack, appendMode, key, value, callerMemberName, callerFilePath, callerLineNumber);
            }
            else if (assetPatchType.Equals(AssetPatchType.MapProperty))
            {
                if (typeof(T).Equals(typeof(bool)))
                {
                    asset.PatchMapProperty(contentPack, key, (bool)(object)value, callerMemberName, callerFilePath, callerLineNumber);
                }
                else if (typeof(T).Equals(typeof(string)))
                {
                    asset.PatchMapProperty(contentPack, appendMode, key, (string)(object)value, callerMemberName, callerFilePath, callerLineNumber);
                }
            }
        }

        /// <summary>
        /// Helper method to patch a <see cref="Dictionary{TKey, TValue}"/>
        /// asset.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="Dictionary{TKey,
        /// TValue}"/>
        /// value to work with.</typeparam>
        /// <param name="appendMode">See <see cref="Patch{T}"/>'s <paramref
        /// name="appendMode"/>.</param>
        /// <param name="asset">The asset to patch.</param>
        /// <param name="value">The <typeparamref name="T"/> value to
        /// set.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="key">The <see cref="Dictionary{TKey, TValue}"/>
        /// key.</param>
        /// <param name="callerMemberName">The method that invoked <see
        /// cref="Patch{T}"/>.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked <see cref="Patch{T}"/>.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked <see cref="Patch{T}"/>.</param>
        private static void PatchDictionaryEntry<T>(this IAssetData asset, ContentPack contentPack, AppendMode appendMode, string key, T value, string callerMemberName, string callerFilePath, int callerLineNumber)
        {
            bool patch = false;

            if (appendMode.Equals(AppendMode.Append))
            {
                patch = true;
            }
            else
            {
                if (asset.AsDictionary<string, T>().Data.ContainsKey(key))
                {
                    patch = true;
                }
            }

            if (!patch)
            {
                return;
            }

            asset.AsDictionary<string, T>().Data[key] = value;

            contentPack.Trace(
                I18n.Debug_Patched(
                    asset.NameWithoutLocale,
                    $".{key}",
                    callerMemberName,
                    Path.GetFileName(callerFilePath),
                    callerLineNumber
                )
            );
        }

        /// <summary>
        /// Helper method to add to a <see cref="List{T}"/> asset.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="List{T}"/> value to work
        /// with.</typeparam>
        /// <param name="appendMode">See <see cref="Patch{T}"/>'s <paramref
        /// name="appendMode"/>.</param>
        /// <param name="asset">The asset to patch.</param>
        /// <param name="value">The <typeparamref name="T"/> value to
        /// add.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="key">Preferably uniquely identifying text that should
        /// be printed in a debug message.</param>
        /// <param name="callerMemberName">The method that invoked <see
        /// cref="Patch{T}"/>.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked <see cref="Patch{T}"/>.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked <see cref="Patch{T}"/>.</param>
        private static void AddListItem<T>(this IAssetData asset, ContentPack contentPack, AppendMode appendMode, string key, T value, string callerMemberName, string callerFilePath, int callerLineNumber)
        {
            if (appendMode.Equals(AppendMode.Replace))
            {
                return;
            }

            asset.GetData<List<T>>().Add(value);

            contentPack.Trace(
                I18n.Debug_Patched(
                    asset.NameWithoutLocale,
                    $".{key}",
                    callerMemberName,
                    Path.GetFileName(callerFilePath),
                    callerLineNumber
                )
            );
        }

        /// <summary>
        /// Helper method to set or append to a string map property.
        /// </summary>
        /// <remarks>Based on <paramref name="appendMode"/>, either appends
        /// <paramref name="value"/> to the existing <paramref
        /// name="property"/> or replaces it with <paramref
        /// name="value"/>.</remarks>
        /// <param name="mapProperties">The map properties asset.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="appendMode">Whether to append to the property or
        /// replace it.</param>
        /// <param name="property">The map property key.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="callerMemberName">The method that invoked <see
        /// cref="Patch{T}"/>.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked <see cref="Patch{T}"/>.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked <see cref="Patch{T}"/>.</param>
        private static void PatchMapProperty(this IAssetData mapProperties, ContentPack contentPack, AppendMode appendMode, string property, string value, string callerMemberName, string callerFilePath, int callerLineNumber)
        {
            mapProperties.AsMap().Data.Properties[property] = appendMode.Equals(AppendMode.Replace)
                || !mapProperties.AsMap().Data.Properties.ContainsKey(property)
                    ? value
                    : string.Join(
                        ' ',
                        mapProperties.AsMap().Data.Properties[property],
                        value
                    );

            contentPack.Trace(
                I18n.Debug_Patched(
                    mapProperties.NameWithoutLocale,
                    $".{property}",
                    callerMemberName,
                    Path.GetFileName(callerFilePath),
                    callerLineNumber
                )
            );
        }

        /// <summary>
        /// Helper method to configure a Boolean map property.
        /// </summary>
        /// <remarks>Sets <paramref name="property"/> to <c>T</c> if
        /// <paramref name="value"/> is <c>true</c> or ensures it's not set
        /// otherwise.</remarks>
        /// <param name="mapProperties">The map properties asset.</param>
        /// <param name="contentPack">The <see cref="ContentPack"/>.</param>
        /// <param name="property">The map property key.</param>
        /// <param name="value">The value to consider while setting the map
        /// property.</param>
        /// <param name="callerMemberName">The method that invoked <see
        /// cref="Patch{T}"/>.</param>
        /// <param name="callerFilePath">The file containing the method that
        /// invoked <see cref="Patch{T}"/>.</param>
        /// <param name="callerLineNumber">The line number of the file
        /// containing the method that invoked <see cref="Patch{T}"/>.</param>
        private static void PatchMapProperty(this IAssetData mapProperties, ContentPack contentPack, string property, bool value, string callerMemberName, string callerFilePath, int callerLineNumber)
        {
            if (value)
            {
                mapProperties.AsMap().Data.Properties[property] = "T";
            }
            else
            {
                if (mapProperties.AsMap().Data.Properties.ContainsKey(property))
                {
                    mapProperties.AsMap().Data.Properties.Remove(property);
                }
            }

            contentPack.Trace(
                I18n.Debug_Patched(
                    mapProperties.NameWithoutLocale,
                    $".{property}",
                    callerMemberName,
                    Path.GetFileName(callerFilePath),
                    callerLineNumber
                )
            );
        }
    }
}
