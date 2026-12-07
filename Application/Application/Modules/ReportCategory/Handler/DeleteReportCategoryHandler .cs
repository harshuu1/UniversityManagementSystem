using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;

namespace Application.Modules.ReportCategory.Handler
{
    public class DeleteReportCategoryHandler(IReportCategory _repository) : IRequestHandler<DeleteReportCategoryCommand, bool>
    {
        public async Task<bool> Handle(DeleteReportCategoryCommand request, CancellationToken cancellationToken)
        {
          return await _repository.Delete(request.Id);        
        }
    }
}
