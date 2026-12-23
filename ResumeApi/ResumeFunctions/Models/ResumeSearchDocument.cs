using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;

namespace ResumeFunctions.Models
{
    public class ResumeSearchDocument
    {
        [SimpleField(IsKey =true)]
        public string Id { get; set; } = string.Empty;

        [SearchableField]
        public string CandidateName { get; set; } = string.Empty;

        [SearchableField(AnalyzerName = "en.lucene")]
        public String Content { get; set; } = String.Empty;

        [SimpleField(IsFacetable = true, IsFilterable = true)]
        public IList<string> skills = new List<string>();
    }
}
