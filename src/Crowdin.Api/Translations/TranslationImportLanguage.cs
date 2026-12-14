using System.Collections.Generic;
using JetBrains.Annotations;
using Newtonsoft.Json;

#nullable enable annotations

namespace Crowdin.Api.Translations
{
    [PublicAPI]
    public class TranslationImportLanguage
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("files")]
        public List<TranslationImportFile> Files { get; set; }

        [JsonProperty("skipped")]
        public TranslationImportSkipped Skipped { get; set; }

        /// <summary>
        /// QA check counts, or null if the <see href="https://support.crowdin.com/developer/api/v2/#tag/Translations/operation/api.projects.translations.imports.report.get">import report</see> contains no counts.
        /// </summary>
        [JsonProperty("skippedQaCheckCategories")]
        [JsonConverter(typeof(ImportSkippedQaCheckCategoriesConverter))]
        public ImportSkippedQaCheckCategories? SkippedQaCheckCategories { get; set; }
    }
}
