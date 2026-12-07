using Application.Modules.TileLayout.Commands;
using Interfaces;
using MediatR;

namespace Application.Modules.TileLayout.Handler
{
    // NOTE:
    // We use 'Unit' as the return type because this command does not return any data.
    // In MediatR, 'Unit' is the equivalent of 'void' for async request handlers.
    // It simply indicates that the operation completed successfully without returning a value.
    public class SaveTileLayoutHandler(ITileLayout repository) : IRequestHandler<TileLayoutCommands.SaveTileLayoutCommand, Unit>
    {
        private readonly ITileLayout _repository = repository;

        public async Task<Unit> Handle(TileLayoutCommands.SaveTileLayoutCommand request, CancellationToken cancellationToken)
        {
            await _repository.SaveLayout(request.LayoutList, request.IsPreview);

            return Unit.Value;
        }
    }
}
