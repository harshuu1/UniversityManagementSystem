using Entities.Models.GrievanceTicket;
using Entities.Models.RuleCriteria;

namespace BusinessRule.GrievanceTicket
{
    public class GrievanceTicketRule
    {
        public async Task<string> ValidateAllRule(GrievanceTicketModel grievanceticket, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_GrievanceTicket(GrievanceTicketModel grievanceticket)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
