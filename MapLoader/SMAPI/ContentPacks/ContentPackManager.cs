using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models;
using MapLoader.SMAPI.ContentPacks.Exceptions;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley.Extensions;
using System;
using System.Collections.Generic;

namespace MapLoader.SMAPI.ContentPacks
{
    /// <summary>
    /// Sets up content packs.
    /// </summary>
    internal class ContentPackManager
    {
        private readonly ModManager _modManager;
        private readonly ModAssets _assets;
        private readonly Dictionary<string, IContentPack> _iContentPacks;
        private readonly ContentPackList _contentPacks;
        private readonly ModelManager _prototypeModelManager;
        private readonly HashSet<string>? _preInitializationAssetKeys;

        /// <inheritdoc cref="ModManager.BasePath"/>
        public string BasePath => _modManager.BasePath;

        /// <summary>
        /// A list of loaded content packs.
        /// </summary>
        public ContentPackList ContentPacks => _contentPacks;

        /// <summary>
        /// The paths of assets included with the mod.
        /// </summary>
        public ModAssets ModAssets => _assets;

        /// <summary>
        /// The prototype root <see cref="Data"/>.
        /// </summary>
        public Data PrototypeData => _prototypeModelManager.Data;

        /// <summary>
        /// The prototype root <see cref="ModelTree"/>.
        /// </summary>
        public ModelTree PrototypeModelTree => _prototypeModelManager.ModelTree;

        /// <inheritdoc cref="ModManager.DocKey"/>
        public string DocKey(string key) => _modManager.DocKey(key);

        /// <inheritdoc cref="ModManager.LoadModAsset"/>
        public T LoadModAsset<T>(string relativePath) where T : notnull => _modManager.LoadModAsset<T>(relativePath);

        /// <inheritdoc cref="ModManager.InvalidateAssetCache"/>
        public void InvalidateAssetCache(string assetKey) => _modManager.InvalidateAssetCache(assetKey);

        /// <inheritdoc cref="ConsoleManager.Trace"/>
        public void Trace(string message) => _modManager.ConsoleManager.Trace(message);

        /// <inheritdoc cref="ConsoleManager.Debug"/>
        public void Debug(string message) => _modManager.ConsoleManager.Debug(message);

        /// <inheritdoc cref="ConsoleManager.Log"/>
        public void Log(string message) => _modManager.ConsoleManager.Log(message);

        /// <inheritdoc cref="ConsoleManager.Warn"/>
        public void Warn(string message, bool prettyPrint = false) => _modManager.ConsoleManager.Warn(message, prettyPrint);

        /// <inheritdoc cref="ConsoleManager.Error"/>
        public void Error(string message, bool prettyPrint = false) => _modManager.ConsoleManager.Error(message, prettyPrint);

        /// <summary>
        /// Initializes a <see cref="ContentPackManager"/>.
        /// </summary>
        /// <param name="modManager">The <see cref="ModManager"/>.</param>
        public ContentPackManager(ModManager modManager)
        {
            _modManager = modManager;

            try
            {
                _assets = JsonUtil.Json.Deserialize<ModAssets>(modManager.AssetsExtraField)!;
            }
            catch (Exception)
            {
                throw new InternalException(Criticality.ModBreaking, I18n.Error_Manifest_NoAssets());
            }

            _assets.NormalizePaths(modManager.BasePath);

            _iContentPacks = new();

            foreach (IContentPack iContentPack in modManager.ContentPacks)
            {
                _iContentPacks[iContentPack.Manifest.UniqueID] = iContentPack;
            }

            _contentPacks = new();
            _prototypeModelManager = new(this);
            _preInitializationAssetKeys = new();
        }

        /// <summary>
        /// Begin dispatching events.
        /// </summary>
        public void HandleEvents()
        {
            ContentPack? contentPack = null;
            HashSet<string> dispatchAssetKeys = new();

            foreach (KeyValuePair<string, IContentPack> iContentPack in _iContentPacks)
            {
                try
                {
                    contentPack = new(this, iContentPack.Value);
                }
                catch (InternalContentPackFailedException)
                {
                }

                if (contentPack is not null)
                {
                    _contentPacks.Add(contentPack);
                    dispatchAssetKeys.AddRange(contentPack.DispatchAssetKeys);
                }
            }

            // Invalidate assets that were handled between launching the game
            // and IGameLoopEvents.GameLaunched since we did not get a chance
            // to patch those
            foreach (string assetKey in _preInitializationAssetKeys!)
            {
                if (dispatchAssetKeys.Contains(assetKey))
                {
                    _modManager.InvalidateAssetCache(assetKey);
                }
            }

            _modManager.ConsoleManager.ContentPacksInitialized(this);
        }

        /// <summary>
        /// <inheritdoc cref="ModManager.OnAssetRequested"/>
        /// </summary>
        /// <param name="sender"><inheritdoc cref="ModManager.OnAssetRequested"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="ModManager.OnAssetRequested"
        /// path="/param[@name='e']"/></param>
        internal void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            _preInitializationAssetKeys?.Add(e.NameWithoutLocale.ToString()!);

            foreach (ContentPack contentPack in _contentPacks)
            {
                contentPack.Handle(EventType.AssetRequested, e);
            }
        }

        /// <summary>
        /// <inheritdoc cref="ModManager.OnSaveCreating"/>
        /// </summary>
        /// <param name="sender"><inheritdoc cref="ModManager.OnSaveCreating"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="ModManager.OnSaveCreating"
        /// path="/param[@name='e']"/></param>
        internal void OnSaveCreating(object? sender, SaveCreatingEventArgs e)
        {
            foreach (ContentPack contentPack in _contentPacks)
            {
                contentPack.Handle(EventType.SaveCreating, e);
            }
        }

        /// <summary>
        /// <inheritdoc cref="ModManager.OnDayStarted"/>
        /// </summary>
        /// <param name="sender"><inheritdoc cref="ModManager.OnDayStarted"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="ModManager.OnDayStarted"
        /// path="/param[@name='e']"/></param>
        internal void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            foreach (ContentPack contentPack in _contentPacks)
            {
                contentPack.Handle(EventType.DayStarted, e);
            }
        }
    }
}
