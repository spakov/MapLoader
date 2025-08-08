using StardewModdingAPI;

namespace MapLoader
{
    /// <summary>
    /// The mod entrypoint.
    /// </summary>
    internal sealed class ModEntry : Mod
    {
        private ModManager? _modManager;

        /// <inheritdoc/>
        public override void Entry(IModHelper helper)
        {
            _modManager = new ModManager(ModManifest, Helper, Monitor);

            helper.Events.GameLoop.GameLaunched += _modManager.OnGameLaunched;
            helper.Events.Content.AssetRequested += _modManager.OnAssetRequested;
            helper.Events.GameLoop.SaveCreating += _modManager.OnSaveCreating;
            helper.Events.GameLoop.DayStarted += _modManager.OnDayStarted;
        }
    }
}
