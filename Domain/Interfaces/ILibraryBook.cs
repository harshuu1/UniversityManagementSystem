using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryBook;
using DTOs.LibraryBook;

namespace Interfaces
    {
    public interface ILibraryBook
    {
        Task<Response>GetLibraryBook(Request request);
        Task<List<LibraryBookModel>> GetAllLibraryBook();
        Task<LibraryBookModel?> GetLibraryBookById(Int32 id);
        Task<Response> GetLibraryBook_LibraryBookListProfile(Request request);
        Task<IEnumerable<LibraryBookReferenceResponse>> GetLibraryBookReferencesAsync(Int32 librarybookId);
        Task<CreationResponseModel<Int32>>CreateLibraryBook(LibraryBookModel librarybook);
        Task<CreationResponseModel<Int32>>UpdateLibraryBook(LibraryBookModel librarybook);
        Task<bool>DeleteLibraryBook(Int32 id);
        Task<CreationResponseModel<Int32>>CreateLibraryBookForm(LibraryBookModel librarybook);
        Task<CreationResponseModel<Int32>>UpdateLibraryBookForm(LibraryBookModel librarybook);
    }
}
