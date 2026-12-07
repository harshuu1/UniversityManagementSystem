using Entities.Models.StudentDocument;
using Entities.Models.RuleCriteria;

namespace BusinessRule.StudentDocument
{
    public class StudentDocumentRule
    {
        public async Task<string> ValidateAllRule(StudentDocumentModel studentdocument, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_StudentDocument(StudentDocumentModel studentdocument)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
