using Entities.Models.LmsAssignmentSubmission;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LmsAssignmentSubmission
{
    public class LmsAssignmentSubmissionRule
    {
        public async Task<string> ValidateAllRule(LmsAssignmentSubmissionModel lmsassignmentsubmission, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_LmsAssignmentSubmission(LmsAssignmentSubmissionModel lmsassignmentsubmission)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
