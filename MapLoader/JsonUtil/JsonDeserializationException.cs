using System;
using System.Text.Json;

namespace MapLoader.JsonUtil
{
    /// <summary>
    /// Represents a failure to deserialize a JSON file.
    /// </summary>
    internal class JsonDeserializationException : Exception
    {
        private readonly JsonTokenType _inferredType;

        /// <summary>
        /// The token type inferred by <see cref="JsonSerializer"/>.
        /// </summary>
        public JsonTokenType InferredType => _inferredType;

        /// <summary>
        /// Initializes a <see cref="JsonDeserializationException"/>.
        /// </summary>
        /// <remarks>Suitable for use when the error is not related to
        /// a specific token.</remarks>
        /// <param name="message"></param>
        public JsonDeserializationException(string message) : base(message)
        {
        }

        /// <summary>
        /// <inheritdoc cref="JsonDeserializationException(string)"/>
        /// </summary>
        /// <remarks>Suitable for use when the error is related to a specific
        /// token.</remarks>
        /// <param name="inferredType"><inheritdoc cref="InferredType"
        /// path="/summary"/></param>
        public JsonDeserializationException(JsonTokenType inferredType) : base()
        {
            _inferredType = inferredType;
        }
    }
}
