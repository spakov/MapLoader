using System;
using System.Text.Json;

namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a configuration field's value being an unsupported type.
    /// </summary>
    internal class FieldUnsupportedTypeException : FieldException
    {
        private readonly string _expectedType;
        private readonly string _inferredType;

        /// <summary>
        /// The name of the type expected by the configuration schema.
        /// </summary>
        public string ExpectedType => _expectedType;

        /// <summary>
        /// The name of the type inferred by <see cref="JsonUtil.Json"/>.
        /// </summary>
        public string InferredType => _inferredType;

        /// <summary>
        /// Initializes a <see cref="FieldUnsupportedTypeException"/>.
        /// </summary>
        /// <param name="expectedType"><inheritdoc cref="ExpectedType"
        /// path="/summary"/></param>
        /// <param name="inferredType"><inheritdoc cref="InferredType"
        /// path="/summary"/></param>
        public FieldUnsupportedTypeException(Type expectedType, JsonTokenType inferredType) : base()
        {
            _expectedType = Field.PrettyType(expectedType, withArticle: true);

            _inferredType = inferredType switch
            {
                JsonTokenType.Comment => I18n.Error_Json_Comment(),
                JsonTokenType.EndArray => I18n.Error_Json_EndArray(),
                JsonTokenType.EndObject => I18n.Error_Json_EndObject(),
                JsonTokenType.False => "false",
                JsonTokenType.None => I18n.Error_Json_None(),
                JsonTokenType.Null => "null",
                JsonTokenType.Number => I18n.Error_Json_Number(),
                JsonTokenType.PropertyName => I18n.Error_Json_PropertyName(),
                JsonTokenType.StartArray => I18n.Error_Json_StartArray(),
                JsonTokenType.StartObject => I18n.Error_Json_StartObject(),
                JsonTokenType.String => I18n.Error_Json_String(),
                JsonTokenType.True => "true",
                _ => I18n.Error_Json_Unknown(),
            };
        }
    }
}
