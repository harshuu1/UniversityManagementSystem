using AutoMapper;
using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static DapperDB.DapperDbContext;

public class UpdateDynamicPredefinedQueryHandler( IPredefinedQueryRepository repository, DbContext context, IMapper mapper) : IRequestHandler<UpdateDynamicPredefinedQueryCommand, bool>
{
    private readonly IPredefinedQueryRepository _repository = repository;
    private readonly DbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<bool> Handle(UpdateDynamicPredefinedQueryCommand request, CancellationToken cancellationToken)
    {

        if (await _repository.IsPredefinedQueryExistsAsync(request.Model.Name,request.Model.Id))
        {
            throw new ValidationException(
                $"Predefined Query with name '{request.Model.Name}' already exists."
            );
        }

        if (request.Model.QueryTypeId == 3)
        {
            // Skip pagination
            request.Model.PageOffSet = 0;
            request.Model.PageSize = 0;
        }
        else
        {
            if (request.Model.PageOffSet <= 0)
            {
                throw new ValidationException("Page offset is required and must be greater than zero.");
            }

            if (request.Model.PageSize <= 0)
            {
                throw new ValidationException("Page size is required and must be greater than zero.");
            }
        }

        if (request == null)
            throw new ValidationException("Update predefined query request is required.");

        if (request.Model == null)
            throw new ValidationException("Predefined query details are required for update.");

        using var conn = _context.CreateConnection();
        conn.Open();

        var dtModel = _mapper.Map<PredefinedQueryModel>(request.Model);

        // 1️ VALIDATE (throws exception automatically if invalid)
        await _repository.ValidatePredefinedQuery(dtModel, conn);

        // 2️ UPDATE
        bool updated = await _repository.Update(dtModel);
        if (!updated)
            throw new InvalidOperationException($"Failed to update predefined query with ID {dtModel.ID}.");

        // 3️ KPI RECALCULATION (throws exception if fails)
        await _repository.RecalculateKpis(dtModel, conn);

        return true;
    }
}
