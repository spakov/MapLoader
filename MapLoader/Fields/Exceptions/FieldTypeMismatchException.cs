using System;

namespace MapLoader.Fields.Exceptions
{
    /// <summary>
    /// Represents a configuration field's value not matching the type expected
    /// by the configuration schema.
    /// </summary>
    internal class FieldTypeMismatchException : FieldException
    {
        private readonly string _expectedType;
        private readonly string _inferredType;

        /// <summary>
        /// The name of the type expected by the configuration schema.
        /// </summary>
        public string ExpectedType => _expectedType;

        /// <summary>
        /// The name of the type that was selected based on the type inferred
        /// by <see cref="JsonUtil.Json"/>.
        /// </summary>
        public string InferredType => _inferredType;

        /// <summary>
        /// Initializes a <see cref="FieldTypeMismatchException"/>.
        /// </summary>
        /// <param name="expectedType"><inheritdoc cref="ExpectedType"
        /// path="/summary"/></param>
        /// <param name="inferredType"><inheritdoc cref="InferredType"
        /// path="/summary"/></param>
        public FieldTypeMismatchException(Type expectedType, Type inferredType) : base()
        {
            this._expectedType = Field.PrettyType(expectedType, withArticle: true);
            this._inferredType = Field.PrettyType(inferredType, withArticle: true);
        }
    }
}
