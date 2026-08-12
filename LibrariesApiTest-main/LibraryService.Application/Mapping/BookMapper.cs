using LibraryService.Application.DTOs;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Mapping
{
    public static class BookMapper
    {
        public static BookForm? ToForm(Book? book)
        {
            if (book == null)
                return null;

            return new BookForm
            {
                Id = book.Id,
                Name = book.Name,
                Category = book.Category,
                LibraryId = book.LibraryId
            };
        }

        public static Book? ToEntity(BookForm? form)
        {
            if (form == null)
                return null;

            return new Book
            {
                Id = form.Id,
                Name = form.Name,
                Category = form.Category,
                LibraryId = form.LibraryId
            };
        }
    }
}
