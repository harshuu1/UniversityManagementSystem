using Entities.Models.LmsCourseContent;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LmsCourseContent
{
    public class LmsCourseContentRule
    {
        public async Task<string> ValidateAllRule(LmsCourseContentModel lmscoursecontent, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_LmsCourseContent(LmsCourseContentModel lmscoursecontent)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
