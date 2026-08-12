using LibraryService.Application.DTOs;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Mapping
{
    public static class LibraryMapper
    {
        public static LibraryForm? ToForm(Library? library)
        {
            if (library == null)
                return null;

            return new LibraryForm
            {
                Id = library.Id,
                Name = library.Name,
                Location = library.Location
            };
        }

        public static Library? ToEntity(LibraryForm? form)
        {
            if (form == null)
                return null;

            return new Library
            {
                Id = form.Id,
                Name = form.Name,
                Location = form.Location
            };
        }
    }
}
