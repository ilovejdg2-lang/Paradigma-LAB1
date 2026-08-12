using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Services
{
    public class LibrariesService : ILibrariesService
    {
        private readonly ILibraryRepository _libraryRepository;

        public LibrariesService(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public Task<IEnumerable<Library>> Get(int[]? ids)
        {
            return _libraryRepository.GetAsync(ids);
        }

        public Task<Library> Add(Library library)
        {
            return _libraryRepository.AddAsync(library);
        }

        public Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries)
        {
            return _libraryRepository.AddRangeAsync(libraries);
        }

        public Task<Library> Update(Library library)
        {
            return _libraryRepository.UpdateAsync(library);
        }

        public Task<bool> Delete(Library library)
        {
            // Preserved stub — out of product scope for this change
            return _libraryRepository.DeleteAsync(library);
        }
    }
}
