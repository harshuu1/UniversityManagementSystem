using Application.Modules.FileIntegration.Queries;
using Interfaces;
using MediatR;

public class GetDetailFileIntegrationUsageHandler(IFileIntegration _repository)
    : IRequestHandler<GetDetailFileIntegrationUsageQuery, List<Dictionary<string, object>>>
{
    public async Task<List<Dictionary<string, object>>> Handle(
        GetDetailFileIntegrationUsageQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Id), "Header Id must be greater than zero.");

        var list = await _repository.GetDetailFileIntegrationUsage(request.Id);

        int maxVisible = 3;

        if (list.Count > maxVisible)
        {
            int remaining = list.Count - maxVisible;

            var visibleList = list.Take(maxVisible).ToList();

            visibleList.Add(new Dictionary<string, object>
            {
                { "HeaderIntegrationName", $"+{remaining} more..." },
                { "DetailIntegrationName", $"+{remaining} more..." }
            });

            return visibleList;
        }

        return list;
    }
}
