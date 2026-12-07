using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class BulkInsertOrUpdateParametersHandler(IPredefinedQueryParameter repo, IPredefinedQueryRepository queryRepo): IRequestHandler<BulkInsertOrUpdateParametersCommand, bool>
    {
        private readonly IPredefinedQueryParameter _repo = repo;
        private readonly IPredefinedQueryRepository _queryRepo = queryRepo;

        public async Task<bool> Handle(
            BulkInsertOrUpdateParametersCommand request,
            CancellationToken cancellationToken)
        {
            var model = request.PredefinedModel;

            if (model == null)
                throw new ValidationException("Predefined query request data is required.");

            int predefinedId = 0;

            // Validate dynamic query
            if (model.predefinedQuery != null &&
                !string.IsNullOrWhiteSpace(model.predefinedQuery.DynamicQuery))
            {
                var query = model.predefinedQuery.DynamicQuery.Trim();
                if (!query.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Dynamic query must start with SELECT.");

                var test = await _queryRepo.ExecuteTestQuery(query);
                if (!test.Success)
                    throw new InvalidOperationException("Dynamic query test execution failed.");
            }

            // Create or update predefined query
            if (model.predefinedQuery != null)
            {
                if (model.predefinedQuery.ID == 0)
                {
                    var addResult = await _queryRepo.Create(model.predefinedQuery);
                    if (addResult <= 0)
                        throw new InvalidOperationException("Failed to create predefined query.");

                    predefinedId = addResult;
                }
                else
                {
                    var updateResult = await _queryRepo.Update(model.predefinedQuery);
                    if (!updateResult)
                        throw new InvalidOperationException($"Failed to update predefined query with ID {model.predefinedQuery.ID}.");

                    predefinedId = model.predefinedQuery.ID;
                }
            }

            // Process parameters
            if (model.parameters != null && model.parameters.Any())
            {
                foreach (var p in model.parameters)
                {
                    p.PredefinedQueriesID = predefinedId;
                    if (string.IsNullOrEmpty(p.Description))
                        p.Description = $"Parameter for {p.ParamName}";
                }

                await _repo.BulkInsertOrUpdate(model.parameters);
            }

            // Remove old parameters
            if (model.predefinedQuery != null && model.predefinedQuery.ID > 0)
            {
                var keepIds = model.parameters?
                    .Select(p => p.ID)
                    .Where(id => id > 0)
                    .ToList() ?? new List<int>();

                await _repo.DeleteParametersNotInList(model.predefinedQuery.ID, keepIds);
            }

            return true;
        }
    }
}
