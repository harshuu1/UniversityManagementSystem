using Entities.Models.Integration;

namespace Interfaces
{
    public interface IIntegration
    {
        Task<int> CreateIntegration(IntegrationModel integration);
        Task<int> UpdateIntegration(int id, IntegrationModel integration);
    }
}