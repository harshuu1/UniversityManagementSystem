using Entities.Models.PlacementDrive;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PlacementDrive
{
    public class PlacementDriveRule
    {
        public async Task<string> ValidateAllRule(PlacementDriveModel placementdrive, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PlacementDrive(PlacementDriveModel placementdrive)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
