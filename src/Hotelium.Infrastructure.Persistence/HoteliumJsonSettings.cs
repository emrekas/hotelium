using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Hotelium.Infrastructure.Persistence
{
    public static class HoteliumJsonSettings
    {
        public static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        public static JsonSerializerSettings CreateSerializerSettings(Formatting formatting = Formatting.Indented)
        {
            return new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Culture = CultureInfo.InvariantCulture,
                DateParseHandling = DateParseHandling.None,
                DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind,
                FloatParseHandling = FloatParseHandling.Decimal,
                ObjectCreationHandling = ObjectCreationHandling.Replace,
                NullValueHandling = NullValueHandling.Include,
                Formatting = formatting,
                Converters = new List<JsonConverter>
                {
                    new StringEnumConverter(),
                    new UlongStringConverter()
                }
            };
        }

        public static JsonSerializerSettings CreateCanonicalSettings()
        {
            return CreateSerializerSettings(Formatting.None);
        }

        public static JsonTextReader CreateReader(TextReader textReader)
        {
            return new JsonTextReader(textReader)
            {
                Culture = CultureInfo.InvariantCulture,
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal
            };
        }

        public static JObject ParseJObject(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new JsonReaderException("JSON input is empty.");
            }

            using var stringReader = new StringReader(json);
            using JsonTextReader reader = CreateReader(stringReader);

            JToken token = JToken.Load(reader);
            if (token is not JObject obj)
            {
                throw new JsonSerializationException("Expected root JSON token to be an object.");
            }

            if (reader.Read() && reader.TokenType != JsonToken.None)
            {
                throw new JsonReaderException("Unexpected trailing content after root JSON object.");
            }

            return obj;
        }

        public static JObject ToCanonicalPayloadObject<T>(T value)
        {
            string json = JsonConvert.SerializeObject(value, CreateCanonicalSettings());
            return CanonicalizeObject(ParseJObject(json));
        }

        public static JObject CanonicalizeObject(JObject obj)
        {
            return (JObject)CanonicalizeToken(obj);
        }

        public static JToken CanonicalizeToken(JToken token)
        {
            if (token is JObject obj)
            {
                var ordered = new JObject();
                foreach (JProperty property in obj.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    ordered.Add(property.Name, CanonicalizeToken(property.Value));
                }

                return ordered;
            }

            if (token is JArray arr)
            {
                var orderedArray = new JArray();
                foreach (JToken item in arr)
                {
                    orderedArray.Add(CanonicalizeToken(item));
                }

                return orderedArray;
            }

            return token.DeepClone();
        }

        public static string ComputeCanonicalSha256(JObject payloadObject)
        {
            JObject canonical = CanonicalizeObject(payloadObject);
            string canonicalJson = canonical.ToString(Formatting.None);
            byte[] bytes = Utf8NoBom.GetBytes(canonicalJson);

            using var sha256 = SHA256.Create();
            byte[] hash = sha256.ComputeHash(bytes);
            var sb = new StringBuilder(hash.Length * 2);
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }

        public sealed class UlongStringConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType)
            {
                return objectType == typeof(ulong) || objectType == typeof(ulong?);
            }

            public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
            {
                if (value == null)
                {
                    writer.WriteNull();
                    return;
                }

                writer.WriteValue(((ulong)value).ToString(CultureInfo.InvariantCulture));
            }

            public override object? ReadJson(
                JsonReader reader,
                Type objectType,
                object? existingValue,
                JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.Null)
                {
                    if (objectType == typeof(ulong?))
                    {
                        return null;
                    }

                    throw new JsonSerializationException("Cannot convert null value to UInt64.");
                }

                if (reader.TokenType == JsonToken.String)
                {
                    string? raw = reader.Value as string;
                    if (ulong.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out ulong parsed))
                    {
                        return parsed;
                    }

                    throw new JsonSerializationException($"Invalid UInt64 string value '{raw}'.");
                }

                if (reader.TokenType == JsonToken.Integer)
                {
                    try
                    {
                        return Convert.ToUInt64(reader.Value, CultureInfo.InvariantCulture);
                    }
                    catch (Exception ex) when (ex is OverflowException || ex is FormatException || ex is InvalidCastException)
                    {
                        throw new JsonSerializationException($"Invalid UInt64 integer value '{reader.Value}'.", ex);
                    }
                }

                throw new JsonSerializationException($"Unexpected token '{reader.TokenType}' when parsing UInt64.");
            }
        }
    }
}
