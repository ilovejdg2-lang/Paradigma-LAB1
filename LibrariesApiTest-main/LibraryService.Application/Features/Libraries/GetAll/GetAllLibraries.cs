using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LibraryService.Application.DTOs;
using LibraryService.Application.Interfaces;
using MediatR;

namespace LibraryService.Application.Features.Libraries.GetAll
{
    public record GetAllLibrariesQuery : IRequest<IEnumerable<LibraryForm>>;

    public class GetAllLibrariesHandler : IRequestHandler<GetAllLibrariesQuery, IEnumerable<LibraryForm>>
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetAllLibrariesHandler(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<LibraryForm>> Handle(GetAllLibrariesQuery request, CancellationToken cancellationToken)
        {
            var libraries = await _libraryRepository.GetAsync(null);
            return libraries.Select(l => new LibraryForm
            {
                Id = l.Id,
                Name = l.Name,
                Location = l.Location
            });
        }
    }
}
