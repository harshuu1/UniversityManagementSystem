using Entities.Models.LibraryBook;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LibraryBook
{
    public class LibraryBookRule
    {
        public async Task<string> ValidateAllRule(LibraryBookModel librarybook, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_LibraryBook(LibraryBookModel librarybook)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
