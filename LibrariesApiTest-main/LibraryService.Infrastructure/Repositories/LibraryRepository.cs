using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.Infrastructure.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly LibraryContext _context;

        public LibraryRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Library>> GetAsync(int[]? ids)
        {
            var libraries = _context.Libraries.AsQueryable();
            if (ids != null && ids.Any())
                libraries = libraries.Where(x => ids.Contains(x.Id));
            return await libraries.ToListAsync();
        }

        public async Task<Library> AddAsync(Library library)
        {
            await _context.Libraries.AddAsync(library);
            await _context.SaveChangesAsync();
            return library;
        }

        public async Task<Library> UpdateAsync(Library library)
        {
            var existing = await _context.Libraries.SingleAsync(x => x.Id == library.Id);
            existing.Name = library.Name;
            existing.Location = library.Location;
            _context.Libraries.Update(existing);
            await _context.SaveChangesAsync();
            return library;
        }

        public Task<bool> DeleteAsync(Library library)
        {
            throw new System.NotImplementedException();
        }
    }
}
