using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.WebAPI.Domain.Entities;
using LibraryService.WebAPI.Domain.Interfaces;
using LibraryService.WebAPI.Infrastructure.Data;

namespace LibraryService.WebAPI.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Book>> GetAsync(int libraryId, int[] ids)
        {
            // Preserved stub — not part of this refactor's product scope
            throw new System.NotImplementedException();
        }

        public Task<Book> AddAsync(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            throw new System.NotImplementedException();
        }

        public Task<Book> UpdateAsync(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            throw new System.NotImplementedException();
        }

        public Task<bool> DeleteAsync(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            throw new System.NotImplementedException();
        }
    }
}
