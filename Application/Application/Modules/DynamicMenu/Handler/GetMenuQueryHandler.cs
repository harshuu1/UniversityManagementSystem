using DTOs.DynamicMenu;
using Interfaces;
using MediatR;
using static Application.Modules.DynamicMenu.Queries.DynamicMenuQueries;

namespace Application.Modules.DynamicMenu.Handler
{
    public class GetMenuQueryHandler(IDynamicMenu context) : IRequestHandler<GetMenuQuery, List<MenuDTO>>
    {
        public async Task<List<MenuDTO>> Handle(GetMenuQuery request, CancellationToken cancellationToken)
        {
            return await context.GetMenu();
        }
    }
}
