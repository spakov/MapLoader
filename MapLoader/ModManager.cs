using MapLoader.SMAPI;
using MapLoader.SMAPI.ContentPacks;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;
using System.Collections.Generic;

namespace MapLoader
{
    /// <summary>
    /// Manages the mod.
    /// </summary>
    internal class ModManager
    {
        private readonly IManifest _manifest;
        private readonly IModHelper _helper;
        private readonly IMonitor _monitor;
        private readonly ConsoleManager _consoleManager;
        private readonly ContentPackManager _contentPackManager;

        /// <summary>
        /// The mod manifest's <c>Assets</c> extra field as a <see cref="string"/>.
        /// </summary>
        public string? AssetsExtraField => _manifest.ExtraFields["Assets"].ToString();

        /// <summary>
        /// The mod's base path.
        /// </summary>
        public string BasePath => _helper.DirectoryPath;

        /// <summary>
        /// The <see cref="SMAPI.ConsoleManager"/>.
        /// </summary>
        public ConsoleManager ConsoleManager => _consoleManager;

        /// <summary>
        /// Returns a list of content packs that require this mod.
        /// </summary>
        public IEnumerable<IContentPack> ContentPacks => _helper.ContentPacks.GetOwned();

        /// <summary>
        /// The mod's name.
        /// </summary>
        public string Name => _manifest.Name;

        /// <inheritdoc cref="ICommandHelper.Add"/>
        public void AddConsoleCommand(string name, string documentation, Action<string, string[]> callback) => _helper.ConsoleCommands.Add(name, documentation, callback);

        /// <summary>
        /// Returns the i18n <c>doc.<paramref name="key"/></c> entry.
        /// </summary>
        /// <param name="key"></param>
        /// <returns>i18n entry.</returns>
        public string DocKey(string key) => _helper.Translation.Get($"doc.{key}");

        /// <summary>
        /// <inheritdoc cref="IGameContentHelper.InvalidateCache(string)"/>
        /// </summary>
        /// <param name="assetKey"><inheritdoc
        /// cref="IGameContentHelper.InvalidateCache(string)"
        /// path="/param[@name='assetName']"/></param>
        public void InvalidateAssetCache(string assetKey) => _helper.GameContent.InvalidateCache(assetKey);

        /// <summary>
        /// Loads an asset from the mod's own directory.
        /// </summary>
        /// <typeparam name="T">The asset type.</typeparam>
        /// <param name="relativePath">The asset path, relative to the mod's
        /// directory.</param>
        /// <returns>The asset.</returns>
        public T LoadModAsset<T>(string relativePath) where T : notnull => _helper.ModContent.Load<T>(relativePath);

        /// <inheritdoc cref="IMonitor.Log"/>
        /// <remarks>This method is only for <see cref="ConsoleManager"/> to use;
        /// use <see cref="ConsoleManager.Trace"/>, <see
        /// cref="ConsoleManager.Debug"/>, <see cref="ConsoleManager.Log"/>,
        /// <see cref="ConsoleManager.Warn"/>, and <see
        /// cref="ConsoleManager.Error"/> instead.</remarks>
        public void Log(string message, LogLevel level) => _monitor.Log(message, level);

        /// <summary>
        /// Initializes a <see cref="ModManager"/>.
        /// </summary>
        /// <param name="manifest">The mod's <see cref="IManifest"/>.</param>
        /// <param name="helper">The mod's <see cref="IModHelper"/>.</param>
        /// <param name="monitor">The mod's <see cref="IMonitor"/>.</param>
        public ModManager(IManifest manifest, IModHelper helper, IMonitor monitor)
        {
            _manifest = manifest;
            _helper = helper;
            _monitor = monitor;

            I18n.Init(helper.Translation);

            _consoleManager = new(this);
            _contentPackManager = new(this);
        }

        /// <summary>
        /// Handles the <see cref="IGameLoopEvents.GameLaunched"/> event.
        /// </summary>
        /// <param name="sender"><inheritdoc cref="IGameLoopEvents.GameLaunched"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="IGameLoopEvents.GameLaunched"
        /// path="/param[@name='e']"/></param>
        internal void OnGameLaunched(object? sender, GameLaunchedEventArgs e) => _contentPackManager.HandleEvents();

        /// <summary>
        /// Handles the <see cref="IContentEvents.AssetRequested"/> event.
        /// </summary>
        /// <param name="sender"><inheritdoc cref="IContentEvents.AssetRequested"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="IContentEvents.AssetRequested"
        /// path="/param[@name='e']"/></param>
        internal void OnAssetRequested(object? sender, AssetRequestedEventArgs e) => _contentPackManager.OnAssetRequested(sender, e);

        /// <summary>
        /// Handles the <see cref="IGameLoopEvents.SaveCreating"/> event.
        /// </summary>
        /// <param name="sender"><inheritdoc cref="IGameLoopEvents.SaveCreating"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="IGameLoopEvents.SaveCreating"
        /// path="/param[@name='e']"/></param>
        internal void OnSaveCreating(object? sender, SaveCreatingEventArgs e) => _contentPackManager.OnSaveCreating(sender, e);

        /// <summary>
        /// Handles the <see cref="IGameLoopEvents.DayStarted"/> event.
        /// </summary>
        /// <param name="sender"><inheritdoc cref="IGameLoopEvents.DayStarted"
        /// path="/param[@name='sender']"/></param>
        /// <param name="e"><inheritdoc cref="IGameLoopEvents.DayStarted"
        /// path="/param[@name='e']"/></param>
        internal void OnDayStarted(object? sender, DayStartedEventArgs e) => _contentPackManager.OnDayStarted(sender, e);
    }
}
