using Entities.Models.LibraryBookCopy;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LibraryBookCopy
{
    public class LibraryBookCopyRule
    {
        public async Task<string> ValidateAllRule(LibraryBookCopyModel librarybookcopy, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_LibraryBookCopy(LibraryBookCopyModel librarybookcopy)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
