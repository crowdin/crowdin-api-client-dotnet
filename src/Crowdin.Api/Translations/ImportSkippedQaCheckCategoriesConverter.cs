#nullable enable

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Crowdin.Api.Translations
{
    internal sealed class ImportSkippedQaCheckCategoriesConverter : JsonConverter<ImportSkippedQaCheckCategories>
    {
        public override ImportSkippedQaCheckCategories? ReadJson(
            JsonReader reader,
            Type objectType,
            ImportSkippedQaCheckCategories? existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.StartArray)
            {
                if (JArray.Load(reader).Count == 0)
                {
                    return null;
                }

                throw new JsonSerializationException("Expected QA check counts as an object, null, or an empty array.");
            }

            return serializer.Deserialize<ImportSkippedQaCheckCategories>(reader);
        }

        public override bool CanWrite => false;

        public override void WriteJson(
            JsonWriter writer,
            ImportSkippedQaCheckCategories? value,
            JsonSerializer serializer) => throw new NotSupportedException();
    }
}
