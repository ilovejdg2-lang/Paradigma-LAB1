using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LibraryService.Application.DTOs;
using LibraryService.Application.Interfaces;
using MediatR;

namespace LibraryService.Application.Features.Libraries.GetById
{
    public record GetLibraryByIdQuery(int LibraryId) : IRequest<LibraryForm?>;

    public class GetLibraryByIdHandler : IRequestHandler<GetLibraryByIdQuery, LibraryForm?>
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetLibraryByIdHandler(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<LibraryForm?> Handle(GetLibraryByIdQuery request, CancellationToken cancellationToken)
        {
            var library = (await _libraryRepository.GetAsync(new[] { request.LibraryId })).FirstOrDefault();
            if (library == null)
                return null;

            return new LibraryForm
            {
                Id = library.Id,
                Name = library.Name,
                Location = library.Location
            };
        }
    }
}
