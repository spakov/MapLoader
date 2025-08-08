using MapLoader.Fields;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MapLoader.JsonUtil
{
    /// <summary>
    /// An implementation of a <see cref="JsonConverter"/> that attempts to bin
    /// field values into the types acceptable by <see cref="Field"/>s.
    /// </summary>
    internal sealed class ObjectToInferredTypesConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType == JsonTokenType.String
                ? reader.GetString()!
                : reader.TokenType == JsonTokenType.Number
                    ? reader.TryGetInt32(out int value)
                        ? value
                        : new JsonDeserializationException(reader.TokenType)
                    : reader.TokenType == JsonTokenType.True
                        ? true
                        : reader.TokenType == JsonTokenType.False
                            ? false
                            : new JsonDeserializationException(reader.TokenType);
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
