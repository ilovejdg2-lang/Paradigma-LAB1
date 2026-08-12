using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Services
{
    public class BooksService : IBooksService
    {
        private readonly IBookRepository _bookRepository;

        public BooksService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Task<IEnumerable<Book>> Get(int libraryId, int[]? ids)
        {
            // Preserved stub — out of product scope for this change
            return _bookRepository.GetAsync(libraryId, ids);
        }

        public Task<Book> Add(Book book)
        {
            // Preserved stub — out of product scope for this change
            return _bookRepository.AddAsync(book);
        }

        public Task<Book> Update(Book book)
        {
            // Preserved stub — out of product scope for this change
            return _bookRepository.UpdateAsync(book);
        }

        public Task<bool> Delete(Book book)
        {
            // Preserved stub — out of product scope for this change
            return _bookRepository.DeleteAsync(book);
        }
    }
}
