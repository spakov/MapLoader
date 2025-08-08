using MapLoader.DataHelper;
using MapLoader.Models.MCommon;
using MapLoader.SMAPI.EventFilters;
using StardewModdingAPI.Events;
using StardewValley;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MapLoader.SMAPI.EventHandlers.MapEventHandlers
{
    /// <summary>
    /// Handles <see cref="IGameLoopEvents.DayStarted"/> events.
    /// </summary>
    internal class DayStartedEventHandler : ChildEventHandler
    {
        /// <summary>
        /// Initializes a <see cref="DayStartedEventHandler"/>.
        /// </summary>
        /// <param name="mapEventHandler">The <see
        /// cref="ContentPacks.ContentPack"/>'s <see
        /// cref="MapEventHandler"/>.</param>
        public DayStartedEventHandler(MapEventHandler mapEventHandler) : base(mapEventHandler.RootEventHandler, mapEventHandler.Criticality, mapEventHandler.GameLocationKey)
        {
            if (Data.Has(".Map.GroundItems"))
            {
                Dispatch(new DayStartedEventFilter(), GroundItems);
            }
        }

        /// <summary>
        /// Places ground items on the map.
        /// </summary>
        private void GroundItems(EventArgs? _)
        {
            Dictionary<string, Dictionary<string, int>> dropsPerDayByGroundItem = new();
            Dictionary<string, Dictionary<string, int>> maxDropsPerDayByGroundItem = new();
            Dictionary<string, HashSet<string>> allItemsByGroundItem = new();
            Dictionary<string, List<(string, string, int)>> seasonalItemsByGroundItem = new();

            foreach (Data groundItem in Data.Children(".Map.GroundItems"))
            {
                dropsPerDayByGroundItem[groundItem.Path] = new();
                maxDropsPerDayByGroundItem[groundItem.Path] = new();

                foreach (Data itemSet in groundItem.Children("ItemSets"))
                {
                    dropsPerDayByGroundItem[groundItem.Path][itemSet.Path] = 0;
                    maxDropsPerDayByGroundItem[groundItem.Path][itemSet.Path] = itemSet.As<int>("MaximumPerDay", patched: true);

                    foreach (Data item in itemSet.Children("Items"))
                    {
                        if (!allItemsByGroundItem.ContainsKey(groundItem.Path))
                        {
                            allItemsByGroundItem[groundItem.Path] = new();
                        }

                        allItemsByGroundItem[groundItem.Path].Add(item.As<string>("GameItem", patched: true));

                        if (itemSet.As<bool>($"During.{GameLocation.GetSeasonKey()}", patched: true))
                        {
                            if (!seasonalItemsByGroundItem.ContainsKey(groundItem.Path))
                            {
                                seasonalItemsByGroundItem[groundItem.Path] = new();
                            }

                            seasonalItemsByGroundItem[groundItem.Path].Add((itemSet.Path, item.As<string>("GameItem"), item.As<int>("Chance", patched: true)));
                        }
                    }
                }
            }

            foreach (Data groundItem in Data.Children(".Map.GroundItems"))
            {
                int maxIterations = groundItem.As<int>("Area.Width") * groundItem.As<int>("Area.Height");
                int itemsOnGround = 0;

                Rectangle.IterateAction(
                  (x, y) =>
                  {
                      Microsoft.Xna.Framework.Vector2 location = new(x, y);

                      if (GameLocation.Objects.ContainsKey(location))
                      {
                          if (allItemsByGroundItem[groundItem.Path].Contains(GameLocation.Objects[location].ItemId))
                          {
                              itemsOnGround++;
                          }
                      }
                  },
                  groundItem.As<int>("Area.At.X", patched: true),
                  groundItem.As<int>("Area.At.Y", patched: true),
                  groundItem.As<int>("Area.Width", patched: true),
                  groundItem.As<int>("Area.Height", patched: true)
                );

                for (int i = 0; itemsOnGround < groundItem.As<int>("MaximumOnGround", patched: true) && i < maxIterations; i++)
                {
                    if (!seasonalItemsByGroundItem.ContainsKey(groundItem.Path))
                    {
                        continue;
                    }

                    foreach (string itemSet in dropsPerDayByGroundItem[groundItem.Path].Keys.ToList())
                    {
                        if (dropsPerDayByGroundItem[groundItem.Path][itemSet] >= maxDropsPerDayByGroundItem[groundItem.Path][itemSet])
                        {
                            i = maxIterations;
                            break;
                        }
                    }

                    if (i >= maxIterations)
                    {
                        break;
                    }

                    Microsoft.Xna.Framework.Vector2 location = new(
                        Game1.random.Next(groundItem.As<int>("Area.At.X"), groundItem.As<int>("Area.At.X") + groundItem.As<int>("Area.Width")),
                        Game1.random.Next(groundItem.As<int>("Area.At.Y"), groundItem.As<int>("Area.At.Y") + groundItem.As<int>("Area.Height"))
                    );

                    if (GameLocation.Objects.ContainsKey(location))
                    {
                        continue;
                    }

                    (
                        string itemSetPath,
                        string selectedItemId,
                        int chance
                    ) = seasonalItemsByGroundItem[groundItem.Path][Game1.random.Next(0, seasonalItemsByGroundItem[groundItem.Path].Count)];

                    if (Game1.random.Next(0, 100) < chance)
                    {
                        StardewValley.Object @object = new(
                            selectedItemId,
                            initialStack: 1
                        )
                        {
                            // The object displays with the + cursor and can be
                            // added to inventory by the player
                            IsSpawnedObject = true
                        };

                        GameLocation.Objects.Add(location, @object);

                        dropsPerDayByGroundItem[groundItem.Path][itemSetPath]++;
                        itemsOnGround++;
                    }
                }
            }
        }
    }
}
