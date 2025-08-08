using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using System;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Strings</c> assets.
    /// </summary>
    internal class StringsAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="StringsAssetEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public StringsAssetEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            if (Data.Has(".Map.Strings"))
            {
                Dispatch(new AssetRequestedEventFilter("Strings/StringsFromMaps"), PatchMapStrings);
            }
        }

        /// <summary>
        /// Patches in strings on <see cref="IContentEvents.AssetRequested"/>
        /// for <c>Strings/StringsFromMaps</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchMapStrings(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        strings =>
                        {
                            foreach (Data mapString in Data.Children(".Map.Strings"))
                            {
                                strings.Patch(
                                    ContentPack,
                                    AssetPatchType.Dictionary,
                                    AppendMode.Append,
                                    $"{ContentPack.Key}.{mapString.As<string>("Key", patched: true)}",
                                    mapString.As<string>("Value", patched: true)
                                );
                            }
                        }
                    );
                }
            );
        }
    }
}
