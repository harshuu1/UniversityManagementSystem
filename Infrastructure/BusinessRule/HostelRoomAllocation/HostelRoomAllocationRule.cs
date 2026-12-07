using Entities.Models.HostelRoomAllocation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HostelRoomAllocation
{
    public class HostelRoomAllocationRule
    {
        public async Task<string> ValidateAllRule(HostelRoomAllocationModel hostelroomallocation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HostelRoomAllocation(HostelRoomAllocationModel hostelroomallocation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
