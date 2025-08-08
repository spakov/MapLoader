using MapLoader.DataHelper;
using MapLoader.Fields.Enums;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MapLoader.SMAPI.EventHandlers.FarmEventHandlers
{
    /// <summary>
    /// Handles events related to the <c>Data/Quests</c> asset.
    /// </summary>
    internal class QuestsAssetEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="QuestsAssetEventHandler"/>.
        /// </summary>
        /// <param name="farmEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="FarmEventHandler"/>.</param>
        public QuestsAssetEventHandler(FarmEventHandler farmEventHandler) : base(farmEventHandler.RootEventHandler, farmEventHandler.Criticality, farmEventHandler.GameLocationKey)
        {
            if (Data.As<bool>(".Farm.PlaceBuildings.SkipRaisingAnimalsQuest"))
            {
                Dispatch(new AssetRequestedEventFilter("Data/Quests"), PatchQuests);
            }
        }

        /// <summary>
        /// Handles patching quests on <see
        /// cref="IContentEvents.AssetRequested"/> for <c>Data/Quests</c>.
        /// </summary>
        /// <param name="e"><inheritdoc cref="EventArgs"
        /// path="/summary"/></param>
        private void PatchQuests(EventArgs? e)
        {
            e!.Patch(
                ContentPack,
                e =>
                {
                    e.Edit(
                        quests =>
                        {
                            if (Data.As<bool>(".Farm.PlaceBuildings.SkipRaisingAnimalsQuest", patched: true))
                            {
                                string questKey = "6";

                                if (quests.AsDictionary<string, string>().Data.ContainsKey(questKey))
                                {
                                    string quest = quests.AsDictionary<string, string>().Data[questKey];

                                    List<string> questFields = quest.Split('/').ToList();
                                    List<string> nextQuestIDs = questFields[5].Split(' ').ToList();

                                    for (int i = 0; i < nextQuestIDs.Count; i++)
                                    {
                                        if (nextQuestIDs[i].Equals("7") || nextQuestIDs[i].Equals("h7"))
                                        {
                                            nextQuestIDs.RemoveAt(i);
                                            i--;
                                        }
                                    }

                                    questFields[5] = string.Join(' ', nextQuestIDs);

                                    quests.Patch(
                                        ContentPack,
                                        AssetPatchType.Dictionary,
                                        AppendMode.Replace,
                                        questKey,
                                        string.Join('/', questFields)
                                    );
                                }
                            }
                        }
                    );
                }
            );
        }
    }
}
