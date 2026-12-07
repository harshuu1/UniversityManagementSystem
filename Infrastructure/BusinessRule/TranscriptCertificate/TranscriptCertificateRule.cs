using Entities.Models.TranscriptCertificate;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TranscriptCertificate
{
    public class TranscriptCertificateRule
    {
        public async Task<string> ValidateAllRule(TranscriptCertificateModel transcriptcertificate, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TranscriptCertificate(TranscriptCertificateModel transcriptcertificate)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
