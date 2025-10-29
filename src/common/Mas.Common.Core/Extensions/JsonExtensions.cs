using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mas.Common.Core.Extensions
{
    /// <summary>
    /// Provide JSON extensions
    /// </summary>
    public static class JsonExtensions
    {
        /// <summary>
        /// Deserialize string to a generic typed object
        /// </summary>
        /// <typeparam name="T">Generic Class Object</typeparam>
        /// <param name="text">String value for deserialization</param>
        /// <returns>Serilaized Typed object</returns>
        public static T? Deserialize<T>(this string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return default;
            }
            return JsonConvert.DeserializeObject<T>(text);
        }

        /// <summary>
        /// Serialize the object to a string
        /// </summary>
        /// <param name="jObject">Object to serialize</param>
        /// <param name="format">Format</param>
        /// <param name="delimiters">Delimiters for trim</param>
        /// <returns>A serialized object in string</returns>
        public static string SerializeObject(this IEnumerable<JToken> jObject, Formatting format, char[] delimiters)
        {
            if (CheckIfDelimitersExists(delimiters))
            {
                return string.Empty;
            }
            return JsonConvert.SerializeObject(jObject, format).TrimStart(delimiters[0]).TrimEnd(delimiters[1]);
        }

        /// <summary>
        /// Check JToken type and returns a response either true or false.
        /// </summary>
        /// <param name="token">Incoming JToken</param>
        /// <returns>Boolean response either true or false</returns>
        public static bool IsNullOrEmpty(this JToken token)
        {
            return (token == null) || CheckJTokenObject(token) || CheckJTokenString(token);
        }

        /// <summary>
        /// Check List of JToken elements
        /// </summary>
        /// <param name="token">Incoming JObject</param>
        /// <returns>Boolean response either true or false</returns>
        public static bool IsNullOrEmpty(this JObject jObject)
        {
            if (jObject == null || !jObject.HasValues)
            {
                return true;
            }

            IEnumerable<JToken> jTokens = jObject!.Children();
            for (int i = 0; i < jTokens.Count(); i++)
            {
                if (!IsNullOrEmpty(jTokens.ElementAt(i)))
                {
                    continue;
                }
                return true;
            }
            return false;
        }

        private static bool CheckJTokenObject(JToken token)
        {
            return (token.Type == JTokenType.Array && !token.HasValues) || (token.Type == JTokenType.Object && !token.HasValues);
        }

        private static bool CheckJTokenString(JToken token)
        {
            return (token.Type == JTokenType.String && string.IsNullOrEmpty(token.ToString())) || (token.Type == JTokenType.Null);
        }

        private static bool CheckIfDelimitersExists(char[] delimiters)
        {
            if (delimiters == null || delimiters.Length == 0)
            {
                return true;
            }
            return false;
        }
    }
}
