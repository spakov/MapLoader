using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using System;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>LooseSprites</c> assets.
    /// </summary>
    internal class LooseSpritesAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="LooseSpritesAssetEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public LooseSpritesAssetEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            if (Data.As<bool>(".Map.Game.SignDownArrow"))
            {
                Dispatch(new AssetRequestedEventFilter("LooseSprites/font_bold"), LoadSignDownArrow);
            }
        }

        /// <summary>
        /// Loads in a down arrow usable by signs on <see
        /// cref="IContentEvents.AssetRequested"/> for
        /// <c>LooseSprites/font_bold</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        /// <exception cref="InternalException"></exception>
        private void LoadSignDownArrow(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    if (Data.As<bool>(".Map.Game.SignDownArrow", patched: true))
                    {
                        e.Edit(
                            fontBold =>
                            {
                                IRawTextureData downArrow;

                                try
                                {
                                    downArrow = ContentPack.LoadModAsset<IRawTextureData>(ContentPack.ModAssets.DownArrow);
                                }
                                catch (Exception e)
                                {
                                    throw new InternalException(Criticality, e.Message);
                                }

                                fontBold.AsImage().PatchImage(
                                    downArrow,
                                    targetArea: new Microsoft.Xna.Framework.Rectangle(
                                        new(120, 48),
                                        new(8, 16)
                                    )
                                );
                            }
                        );
                    }
                }
            );
        }
    }
}
