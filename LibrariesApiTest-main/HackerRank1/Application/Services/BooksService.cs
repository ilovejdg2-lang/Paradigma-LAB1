using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.WebAPI.Application.Interfaces;
using LibraryService.WebAPI.Domain.Entities;
using LibraryService.WebAPI.Domain.Interfaces;

namespace LibraryService.WebAPI.Application.Services
{
    public class BooksService : IBooksService
    {
        private readonly IBookRepository _bookRepository;

        public BooksService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Task<IEnumerable<Book>> Get(int libraryId, int[] ids)
        {
            // Preserved stub — not part of this refactor's product scope
            return _bookRepository.GetAsync(libraryId, ids);
        }

        public Task<Book> Add(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            return _bookRepository.AddAsync(book);
        }

        public Task<Book> Update(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            return _bookRepository.UpdateAsync(book);
        }

        public Task<bool> Delete(Book book)
        {
            // Preserved stub — not part of this refactor's product scope
            return _bookRepository.DeleteAsync(book);
        }
    }
}
