using Entities.Models.FacultyMember;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FacultyMember
{
    public class FacultyMemberRule
    {
        public async Task<string> ValidateAllRule(FacultyMemberModel facultymember, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FacultyMember(FacultyMemberModel facultymember)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
