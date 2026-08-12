using System.Threading;
using System.Threading.Tasks;
using LibraryService.Application.DTOs;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using MediatR;

namespace LibraryService.Application.Features.Libraries.Create
{
    public record CreateLibraryCommand(string Name, string Location) : IRequest<LibraryForm>;

    public class CreateLibraryHandler : IRequestHandler<CreateLibraryCommand, LibraryForm>
    {
        private readonly ILibraryRepository _libraryRepository;

        public CreateLibraryHandler(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<LibraryForm> Handle(CreateLibraryCommand request, CancellationToken cancellationToken)
        {
            var library = new Library
            {
                Name = request.Name,
                Location = request.Location
            };

            await _libraryRepository.AddAsync(library);

            return new LibraryForm
            {
                Id = library.Id,
                Name = library.Name,
                Location = library.Location
            };
        }
    }
}
