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
        {
            // Preserved stub — out of product scope for this change
            throw new System.NotImplementedException();
        }

        public Task<Book> AddAsync(Book book)
        {
            // Preserved stub — out of product scope for this change
            throw new System.NotImplementedException();
        }

        public Task<Book> UpdateAsync(Book book)
        {
            // Preserved stub — out of product scope for this change
            throw new System.NotImplementedException();
        }

        public Task<bool> DeleteAsync(Book book)
        {
            // Preserved stub — out of product scope for this change
            throw new System.NotImplementedException();
        }
    }
}
