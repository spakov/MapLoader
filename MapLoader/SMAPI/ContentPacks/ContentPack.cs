using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.Models;
using MapLoader.Models.Exceptions;
using MapLoader.SMAPI.ContentPacks.Exceptions;
using MapLoader.SMAPI.EventHandlers;
using StardewModdingAPI;
using System;
using System.Collections.Generic;
using System.IO;

namespace MapLoader.SMAPI.ContentPacks
{
    /// <summary>
    /// Represents a content pack.
    /// </summary>
    internal class ContentPack
    {
        private readonly ContentPackManager _contentPackManager;
        private readonly IContentPack _iContentPack;
        private readonly Payload _payload;
        private readonly ModelManager _modelManager;
        private readonly RootEventHandler _rootEventHandler;
        private Criticality _failureLevel;

        /// <summary>
        /// The content pack's author.
        /// </summary>
        public string Author => _iContentPack.Manifest.Author;

        /// <summary>
        /// The <see cref="DataHelper.Data"/> object for this content pack.
        /// </summary>
        public Data Data => _modelManager.Data;

        /// <inheritdoc cref="RootEventHandler.DispatchAssetKeys"/>
        public HashSet<string> DispatchAssetKeys => _rootEventHandler.DispatchAssetKeys();

        /// <summary>
        /// The content pack's key.
        /// </summary>
        public string Key => _iContentPack.Manifest.UniqueID;

        /// <inheritdoc cref="ContentPackManager.ModAssets"/>
        public ModAssets ModAssets => _contentPackManager.ModAssets;

        /// <summary>
        /// The content pack's <see cref="ContentPacks.Payload"/>.
        /// </summary>
        public Payload Payload => _payload;

        /// <summary>
        /// The content pack's name.
        /// </summary>
        public string Name => _iContentPack.Manifest.Name;

        /// <summary>
        /// The content pack's version.
        /// </summary>
        public string Version => _iContentPack.Manifest.Version.ToString();

        /// <summary>
        /// Passes SMAPI events to managers so they can handle them.
        /// </summary>
        /// <param name="eventType">The <see
        /// cref="EventType"/></param>.
        /// <param name="eventArgs">The event arguments, if applicable.</param>
        public void Handle(EventType eventType, EventArgs? eventArgs = null) => _rootEventHandler?.Handle(eventType, eventArgs);

        /// <inheritdoc cref="ContentPackManager.InvalidateAssetCache"/>
        public void InvalidateAssetCache(string assetKey) => _contentPackManager.InvalidateAssetCache(assetKey);

        /// <summary>
        /// <inheritdoc cref="IModContentHelper.Load"/>
        /// </summary>
        /// <typeparam name="T"><inheritdoc cref="IModContentHelper.Load"
        /// path="/typeparam[@name='T']"/></typeparam>
        /// <param name="path">The path of the content to load.</param>
        /// <returns></returns>
        public T Load<T>(string path) where T : notnull => _iContentPack.ModContent.Load<T>(path);

        /// <inheritdoc cref="ModManager.LoadModAsset"/>
        public T LoadModAsset<T>(string relativePath) where T : notnull => _contentPackManager.LoadModAsset<T>(relativePath);

        /// <inheritdoc cref="ContentPackManager.Trace"/>
        public void Trace(string message) => _contentPackManager.Trace(I18n.Message_ContentPack(Name, message));

        /// <inheritdoc cref="ContentPackManager.Debug"/>
        public void Debug(string message) => _contentPackManager.Debug(I18n.Message_ContentPack(Name, message));

        /// <inheritdoc cref="ContentPackManager.Warn"/>
        public void Warn(string message) => _contentPackManager.Warn(I18n.Message_ContentPack(Name, message));

        /// <inheritdoc cref="ContentPackManager.Error"/>
        public void Error(string message) => _contentPackManager.Error(I18n.Message_ContentPack(Name, message));

        /// <summary>
        /// Initializes event handlers for the content pack.
        /// </summary>
        /// <param name="contentPackManager">The <see
        /// cref="ContentPackManager"/> for this content pack.</param>
        /// <param name="iContentPack">The <see cref="IContentPack"/> for this
        /// content pack.</param>
        /// <exception cref="InternalContentPackFailedException"></exception>
        public ContentPack(ContentPackManager contentPackManager, IContentPack iContentPack)
        {
            _contentPackManager = contentPackManager;
            _iContentPack = iContentPack;

            _payload = new(contentPackManager.BasePath, Path.GetRelativePath(contentPackManager.BasePath, iContentPack.DirectoryPath));
            _modelManager = new(contentPackManager, this);

            _failureLevel = Criticality.NonBreaking;

            if (_modelManager.Errors.Count > 0)
            {
                foreach (ModelException e in _modelManager.Errors)
                {
                    Warn(e.Message);

                    if (e.Criticality > _failureLevel)
                    {
                        _failureLevel = e.Criticality;
                    }
                }
            }

            LogFailures(internalSource: false);

            if (_failureLevel.Equals(Criticality.NonBreaking))
            {
                try
                {
                    _rootEventHandler = new(this);
                }
                catch (InternalException e)
                {
                    Warn(e.Message);
                    Failed(e.Criticality, internalSource: true);
                    throw new InternalContentPackFailedException(e.Criticality);
                }

                contentPackManager.Log(I18n.Message_ContentPack(Name, I18n.Message_ContentPack_Ready()));
            }
            else
            {
                throw new InternalContentPackFailedException(_failureLevel);
            }
        }

        /// <summary>
        /// Logs a failure.
        /// </summary>
        /// <param name="failureLevel">The failure level.</param>
        /// <param name="internalSource">Whether the failure is from an internal
        /// source (i.e., an <see cref="InternalException"/>).</param>
        private void Failed(Criticality failureLevel, bool internalSource)
        {
            if (failureLevel > this._failureLevel)
            {
                LogFailures(internalSource);
                this._failureLevel = failureLevel;
            }
        }

        /// <summary>
        /// Logs all errors.
        /// </summary>
        /// <param name="internalSource"><inheritdoc cref="Failed"
        /// path="/param[@name='internalSource']"/></param>
        private void LogFailures(bool internalSource)
        {
            switch (_failureLevel)
            {
                case Criticality.ModBreaking:
                    Error(I18n.Error_Level_GameBreaking(I18n.Error_Level_Suffix()));
                    break;

                case Criticality.MapBreaking:
                    Error(I18n.Error_Level_MapBreaking(internalSource ? string.Empty : I18n.Error_Level_Suffix()));
                    break;

                case Criticality.FarmBreaking:
                    Error(I18n.Error_Level_FarmBreaking(internalSource ? string.Empty : I18n.Error_Level_Suffix()));
                    break;

                case Criticality.FarmhouseBreaking:
                    Error(I18n.Error_Level_FarmhouseBreaking(I18n.Error_Level_Suffix()));
                    break;
            }
        }
    }
}
