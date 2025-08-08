using System.Text.Json.Nodes;

namespace MapLoader.DataHelper
{
    /// <summary>
    /// Defines properties and methods that are used to support members
    /// catalogued and presented by a <see cref="Data"/> object.
    /// </summary>
    internal interface IDataMember
    {
        /// <summary>
        /// The path of the member.
        /// </summary>
        public string Path { get; }

        /// <summary>
        /// The value of the member.
        /// </summary>
        public object Value { get; }

        /// <summary>
        /// Generates a JSON document describing the member's runtime
        /// configuration.
        /// </summary>
        /// <returns>A JSON document.</returns>
        public JsonObject GenerateRuntimeJson();

        /// <summary>
        /// Generates a JSON document describing the member's configuration
        /// schema.
        /// </summary>
        /// <returns>A JSON document.</returns>
        public JsonObject GenerateSchemaJson();
    }
}
