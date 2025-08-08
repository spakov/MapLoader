using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using System;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Strings</c> assets.
    /// </summary>
    internal class StringsAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="StringsAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public StringsAssetEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            Dispatch(new AssetRequestedEventFilter("Strings/UI"), PatchStrings);
        }

        /// <summary>
        /// Patches the <c>Strings/UI</c> asset to add strings for the new farm
        /// type.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchStrings(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        uiStrings =>
                        {
                            uiStrings.Patch(
                                ContentPack,
                                AssetPatchType.Dictionary,
                                AppendMode.Append,
                                ContentPack.Key,
                                $"{Data.As<string>(".Farm.Name", patched: true)}_{Data.As<string>(".Farm.Description", patched: true)}"
                            );
                        }
                    );
                }
            );
        }
    }
}
