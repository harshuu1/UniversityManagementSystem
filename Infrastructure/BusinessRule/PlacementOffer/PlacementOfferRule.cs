using Entities.Models.PlacementOffer;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PlacementOffer
{
    public class PlacementOfferRule
    {
        public async Task<string> ValidateAllRule(PlacementOfferModel placementoffer, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PlacementOffer(PlacementOfferModel placementoffer)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
