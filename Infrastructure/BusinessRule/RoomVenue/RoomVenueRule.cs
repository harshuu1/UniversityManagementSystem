using Entities.Models.RoomVenue;
using Entities.Models.RuleCriteria;

namespace BusinessRule.RoomVenue
{
    public class RoomVenueRule
    {
        public async Task<string> ValidateAllRule(RoomVenueModel roomvenue, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_RoomVenue(RoomVenueModel roomvenue)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
