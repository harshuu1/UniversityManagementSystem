using Application.Modules.TileLayout.Commands;
using Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Modules.TileLayout.Handler
{
    public class SwapTileOrderHandler(ITileLayout repository, ILogger<SwapTileOrderHandler> logger) : IRequestHandler<TileLayoutCommands.SwapTileOrderCommand, bool>
    {
        private readonly ITileLayout _repository = repository;
        private readonly ILogger<SwapTileOrderHandler> _logger = logger;

        public async Task<bool> Handle(TileLayoutCommands.SwapTileOrderCommand request, CancellationToken cancellationToken)
        {
            return await _repository.SwapOrder(
                request.Tile1Id,
                request.Tile2Id,
                request.IsPreviewDashboard
            );
        }
    }
}
