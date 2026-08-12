using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids);

        Task<Book> AddAsync(Book book);

        Task<Book> UpdateAsync(Book book);

        Task<bool> DeleteAsync(Book book);
    }
}
