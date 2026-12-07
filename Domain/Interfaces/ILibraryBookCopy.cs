using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryBookCopy;
using DTOs.LibraryBookCopy;

namespace Interfaces
    {
    public interface ILibraryBookCopy
    {
        Task<Response>GetLibraryBookCopy(Request request);
        Task<List<LibraryBookCopyModel>> GetAllLibraryBookCopy();
        Task<LibraryBookCopyModel?> GetLibraryBookCopyById(Int32 id);
        Task<Response> GetLibraryBookCopy_LibraryBookCopyListProfile(Request request);
        Task<IEnumerable<LibraryBookCopyReferenceResponse>> GetLibraryBookCopyReferencesAsync(Int32 librarybookcopyId);
        Task<CreationResponseModel<Int32>>CreateLibraryBookCopy(LibraryBookCopyModel librarybookcopy);
        Task<CreationResponseModel<Int32>>UpdateLibraryBookCopy(LibraryBookCopyModel librarybookcopy);
        Task<bool>DeleteLibraryBookCopy(Int32 id);
        Task<CreationResponseModel<Int32>>CreateLibraryBookCopyForm(LibraryBookCopyModel librarybookcopy);
        Task<CreationResponseModel<Int32>>UpdateLibraryBookCopyForm(LibraryBookCopyModel librarybookcopy);
    }
}
