using Entities.Models.CurriculumSubject;
using Entities.Models.RuleCriteria;

namespace BusinessRule.CurriculumSubject
{
    public class CurriculumSubjectRule
    {
        public async Task<string> ValidateAllRule(CurriculumSubjectModel curriculumsubject, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_CurriculumSubject(CurriculumSubjectModel curriculumsubject)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
