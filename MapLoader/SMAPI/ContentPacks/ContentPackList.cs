using System.Collections.Generic;
using System.Text;

namespace MapLoader.SMAPI.ContentPacks
{
    /// <summary>
    /// A list of content packs.
    /// </summary>
    internal class ContentPackList : List<ContentPack>
    {
        /// <summary>
        /// Initializes a <see cref="ContentPackList"/>.
        /// </summary>
        public ContentPackList() : base()
        {
        }

        /// <summary>
        /// Returns a human-readable list of content packs.
        /// </summary>
        /// <param name="ansiHighlight">If specified, highlight the content
        /// pack key by surrounding with <paramref name="ansiHighlight"/> and
        /// <paramref name="ansiReset"/>.</param>
        /// <param name="ansiReset"><inheritdoc cref="List"
        /// path="/param[@name='ansiHighlight']"/></param>
        /// <returns>A description of the content packs.</returns>
        public string List(string? ansiHighlight = null, string? ansiReset = null)
        {
            StringBuilder listContentPacks = new();

            foreach (ContentPack contentPack in this)
            {
                StringBuilder highlightedKey = new();

                if (ansiHighlight is not null && ansiReset is not null)
                {
                    highlightedKey.Append(ansiHighlight);
                }

                highlightedKey.Append(contentPack.Key);

                if (ansiHighlight is not null && ansiReset is not null)
                {
                    highlightedKey.Append(ansiReset);
                }

                listContentPacks.Append(
                    I18n.Message_ContentPack_Describe(
                        highlightedKey,
                        contentPack.Name,
                        contentPack.Author,
                        contentPack.Version
                    )
                );
                listContentPacks.Append("\r\n");
            }

            return listContentPacks.ToString();
        }

        /// <summary>
        /// Returns a value indicating whether the list contains a <see
        /// cref="ContentPack"/> with the specified <paramref
        /// name="contentPackKey"/>.
        /// </summary>
        /// <param name="contentPackKey">The <see cref="ContentPack.Key"/> for
        /// which to search.</param>
        /// <returns>Whether this <see cref="ContentPackList"/> contains
        /// <paramref name="contentPackKey"/>.</returns>
        public bool ContainsKey(string contentPackKey)
        {
            foreach (ContentPack contentPack in this)
            {
                if (contentPack.Key.Equals(contentPackKey, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns a <see cref="ContentPack"/> with key <paramref
        /// name="contentPackKey"/>.
        /// </summary>
        /// <param name="contentPackKey"><inheritdoc cref="ContainsKey"
        /// path="/param[@name='contentPackKey']"/></param>
        /// <returns>A <see cref="ContentPack"/>.</returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public ContentPack this[string contentPackKey]
        {
            get
            {
                foreach (ContentPack contentPack in this)
                {
                    if (contentPack.Key.Equals(contentPackKey, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return contentPack;
                    }
                }

                throw new KeyNotFoundException();
            }
        }
    }
}
