using MapLoader.DataHelper;
using MapLoader.Exceptions;
using MapLoader.JModels;
using MapLoader.Models.Exceptions;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace MapLoader.JsonUtil
{
    /// <summary>
    /// Implements methods associated with JSON deserialization.
    /// </summary>
    /// <remarks>
    /// <para>This approach is used to allow the mod to handle the majority
    /// of errors itself, rather than relying on <see cref="JsonSerializer"/>
    /// to handle errors in a way that is far less friendly to users.</para>
    /// <para>Not only is it possible to provide more specific and friendly
    /// errors to the user, but it is often possible to present all errors at
    /// the same time instead of one at a time.</para>
    /// </remarks>
    public static class Json
    {
        /// <summary>
        /// Deserializes a JSON file into a <see cref="JModel"/>.
        /// </summary>
        /// <typeparam name="T">The <see cref="JModel"/> into which to
        /// deserialize.</typeparam>
        /// <param name="file">The configuration file from which to deserialize
        /// JSON.</param>
        /// <param name="criticality">The <see cref="Criticality"/> of any
        /// errors that are produced.</param>
        /// <returns>A <see cref="JModel"/> object.</returns>
        /// <exception cref="ModelFileNotFoundException"></exception>
        /// <exception cref="ModelException"></exception>
        /// <exception cref="JsonDeserializationException"></exception>
        public static T Deserialize<T>(string file, Criticality criticality) where T : JModel
        {
            string baseName = file.Split('/').Last();

            string json;
            T? jModel;

            try
            {
                json = File.ReadAllText(file);
            }
            catch (FileNotFoundException)
            {
                throw new ModelFileNotFoundException(criticality, baseName);
            }
            catch (DirectoryNotFoundException)
            {
                throw new ModelFileNotFoundException(criticality, baseName);
            }
            catch (Exception e)
            {
                throw new ModelException(criticality, e.Message);
            }

            try
            {
                jModel = Deserialize<T>(json);
            }
            catch (JsonException e)
            {
                throw new JsonDeserializationException(
                    GenerateErrorMessage(
                        baseName,
                        e.LineNumber,
                        e.BytePositionInLine,
                        e.Path is not null
                            ? PrettyJsonPath(e.Path)
                            : null
                    )
                );
            }

            return jModel!;
        }

        /// <summary>
        /// <inheritdoc cref="JsonSerializer.Deserialize{TValue}(string,
        /// JsonSerializerOptions?)"/>
        /// </summary>
        /// <typeparam name="T"><inheritdoc
        /// cref="JsonSerializer.Deserialize{TValue}(string,
        /// JsonSerializerOptions?)" path="/typeparam[@name='T']"/></typeparam>
        /// <param name="json"><inheritdoc
        /// cref="JsonSerializer.Deserialize{TValue}(string,
        /// JsonSerializerOptions?)" path="/param[@name='json']"/></param>
        /// <returns><inheritdoc
        /// cref="JsonSerializer.Deserialize{TValue}(string,
        /// JsonSerializerOptions?)" path="/returns"/></returns>
        public static T? Deserialize<T>(string? json)
        {
            return json is null
                ? default
                : JsonSerializer.Deserialize<T>(
                    json,
                    new JsonSerializerOptions()
                    {
                        IncludeFields = true,
                        PropertyNameCaseInsensitive = true,
                        ReadCommentHandling = JsonCommentHandling.Skip,
                        Converters = {
                            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                            new ObjectToInferredTypesConverter()
                        }
                    }
                );
        }

        /// <summary>
        /// Serializes a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="document">The <see cref="JsonObject"/> to
        /// serialize.</param>
        /// <returns>Serialized JSON.</returns>
        public static string Serialize(JsonObject document)
        {
            return document.ToJsonString(
                new()
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                }
            );
        }

        /// <summary>
        /// Generates an error message suitable for use with a
        /// <see cref="JsonDeserializationException"/>.
        /// </summary>
        /// <param name="jsonFile">The name of the file being
        /// deserialized.</param>
        /// <param name="lineNumber">The
        /// <see cref="JsonException.LineNumber"/>.</param>
        /// <param name="byteNumber">The
        /// <see cref="JsonException.BytePositionInLine"/>.</param>
        /// <param name="path">The path within the JSON file at which the error
        /// occurred.</param>
        /// <returns>Error message.</returns>
        private static string GenerateErrorMessage(string jsonFile, long? lineNumber, long? byteNumber, string? path)
        {
            StringBuilder error = new();

            error.Append(jsonFile);

            if (lineNumber is not null)
            {
                error.Append($": {I18n.Error_Model_Line(lineNumber)}");

                if (byteNumber is not null)
                {
                    error.Append($", {I18n.Error_Model_Character(byteNumber)}");
                }
            }

            error.Append($": {I18n.Error_Model_CouldNotParse()}");

            if (path is not null)
            {
                error.Append($": {PrettyJsonPath(path)}");
            }

            return error.ToString();
        }

        /// <summary>
        /// Converts the path used by <see cref="JsonSerializer"/> exceptions
        /// to a format that matches those used by <see cref="Data"/>.
        /// </summary>
        /// <param name="jsonPath">The <see
        /// cref="JsonException.Path"/>.</param>
        /// <returns>The pretty-printed JSON path.</returns>
        private static string PrettyJsonPath(string jsonPath)
        {
            string prettyJsonPath;

            prettyJsonPath = jsonPath.TrimStart("$.".ToCharArray());
            prettyJsonPath = prettyJsonPath.Replace('[', '.');
            prettyJsonPath = prettyJsonPath.Replace("]", string.Empty);

            return prettyJsonPath;
        }
    }
}
