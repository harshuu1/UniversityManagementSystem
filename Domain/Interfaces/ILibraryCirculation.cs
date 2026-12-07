using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryCirculation;
using DTOs.LibraryCirculation;
using Entities.Models.LibraryBookCopy;

namespace Interfaces
    {
    public interface ILibraryCirculation
    {
        Task<Response>GetLibraryCirculation(Request request);
        Task<List<LibraryCirculationModel>> GetAllLibraryCirculation();
        Task<LibraryCirculationModel?> GetLibraryCirculationById(Int32 id);
        Task<Response> GetLibraryCirculation_LibraryCirculationListProfile(Request request);
        Task<IEnumerable<LibraryCirculationReferenceResponse>> GetLibraryCirculationReferencesAsync(Int32 librarycirculationId);
        Task<CreationResponseModel<Int32>>CreateLibraryCirculation(LibraryCirculationModel librarycirculation);
        Task<CreationResponseModel<Int32>>UpdateLibraryCirculation(LibraryCirculationModel librarycirculation);
        Task<bool>DeleteLibraryCirculation(Int32 id);
        Task<CreationResponseModel<Int32>>CreateLibraryCirculationForm(LibraryCirculationModel librarycirculation);
        Task<CreationResponseModel<Int32>>UpdateLibraryCirculationForm(LibraryCirculationModel librarycirculation);
   Task<IEnumerable<LibraryBookCopyModel>>  GetLibraryBookCopyByLibraryBookId(Int32 LibraryBookId);
    }
}
