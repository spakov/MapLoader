using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using StardewValley.GameData.Locations;
using System;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Data/Locations</c> asset.
    /// </summary>
    internal class LocationAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="LocationAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public LocationAssetEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter("Data/Locations"), PatchLocation);
        }

        /// <summary>
        /// Patches location data on <see
        /// cref="IContentEvents.AssetRequested"/> for <c>Data/Locations</c>.
        /// </summary>
        /// <remarks>Responsible for updating the existing <see
        /// cref="LocationData"/> asset.</remarks>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchLocation(EventArgs? e)
        {
            string gameLocationKey = $"Farm_{ContentPack.Key}";

            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        locationData =>
                        {
                            LocationData farmLocationData = locationData.AsDictionary<string, LocationData>().Data[gameLocationKey];
                            farmLocationData.DisplayName = @"[LocalizedText Strings\StringsFromCSFiles:MapPage.cs.11064 [EscapedText [FarmName]]]";

                            locationData.Patch(
                                ContentPack,
                                AssetPatchType.Dictionary,
                                AppendMode.Replace,
                                gameLocationKey,
                                farmLocationData
                            );
                        }
                    );
                }
            );
        }
    }
}
