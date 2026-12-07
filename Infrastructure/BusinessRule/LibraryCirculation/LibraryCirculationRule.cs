using Entities.Models.LibraryCirculation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LibraryCirculation
{
    public class LibraryCirculationRule
    {
        public async Task<string> ValidateAllRule(LibraryCirculationModel librarycirculation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_LibraryCirculation(LibraryCirculationModel librarycirculation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
