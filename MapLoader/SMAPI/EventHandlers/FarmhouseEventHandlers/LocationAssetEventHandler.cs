using MapLoader.DataHelper;
using MapLoader.SMAPI.EventFilters;
using StardewValley.GameData.Locations;
using System;

namespace MapLoader.SMAPI.EventHandlers.FarmhouseEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Data/Locations</c> asset.
    /// </summary>
    internal class LocationAssetEventHandler : ChildEventHandler
    {
        /// <inheritdoc
        /// cref="MapEventHandlers.LocationAssetEventHandler.PatchLocationMusic"
        /// />
        private readonly Action<LocationData, Data> _patchLocationMusic;

        /// <summary>
        /// Initializes a <see cref="LocationAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmhouseEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmhouseEventHandler"/>.</param>
        /// <param name="patchLocationMusic"><see
        /// cref="MapEventHandlers.LocationAssetEventHandler.PatchLocationMusic"
        /// />
        /// </param>
        public LocationAssetEventHandler(FarmhouseEventHandler farmhouseEventHandler, Action<LocationData, Data> patchLocationMusic) : base(farmhouseEventHandler.RootEventHandler, farmhouseEventHandler.Criticality, farmhouseEventHandler.GameLocationKey)
        {
            _patchLocationMusic = patchLocationMusic;
            Dispatch(new AssetRequestedEventFilter("Data/Locations"), PatchLocation);
        }

        /// <summary>
        /// Patches the <c>Data/Locations</c> asset to modify the FarmHouse
        /// location.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs" path="/summary"/></param>
        private void PatchLocation(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        locationData =>
                        {
                            if (Data.As<bool>(".Farmhouse.UseMapMusic", patched: true))
                            {
                                Data.IfHas(".Map.Music", music => _patchLocationMusic(
                                    locationData.AsDictionary<string, LocationData>().Data[GameLocationKey],
                                    music
                                ));
                            }
                        }
                    );
                }
            );
        }
    }
}
