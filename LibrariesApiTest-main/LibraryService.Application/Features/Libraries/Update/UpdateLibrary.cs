using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using MediatR;

namespace LibraryService.Application.Features.Libraries.Update
{
    public record UpdateLibraryCommand(int LibraryId, string Name, string Location) : IRequest<bool>;

    public class UpdateLibraryHandler : IRequestHandler<UpdateLibraryCommand, bool>
    {
        private readonly ILibraryRepository _libraryRepository;

        public UpdateLibraryHandler(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<bool> Handle(UpdateLibraryCommand request, CancellationToken cancellationToken)
        {
            var existing = (await _libraryRepository.GetAsync(new[] { request.LibraryId })).FirstOrDefault();
            if (existing == null)
                return false;

            var library = new Library
            {
                Id = request.LibraryId,
                Name = request.Name,
                Location = request.Location
            };

            await _libraryRepository.UpdateAsync(library);
            return true;
        }
    }
}
