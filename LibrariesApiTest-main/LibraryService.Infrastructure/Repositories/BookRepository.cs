using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Data;

namespace LibraryService.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids)
            => throw new System.NotImplementedException();

        public Task<Book> AddAsync(Book book)
            => throw new System.NotImplementedException();

        public Task<Book> UpdateAsync(Book book)
            => throw new System.NotImplementedException();

        public Task<bool> DeleteAsync(Book book)
            => throw new System.NotImplementedException();
    }
}
