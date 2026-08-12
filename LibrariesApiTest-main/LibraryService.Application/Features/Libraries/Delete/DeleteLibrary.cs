using System.Threading;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using MediatR;

namespace LibraryService.Application.Features.Libraries.Delete
{
    // Stub — not exposed by API in this change
    public record DeleteLibraryCommand(Library Library) : IRequest<bool>;

    public class DeleteLibraryHandler : IRequestHandler<DeleteLibraryCommand, bool>
    {
        private readonly ILibraryRepository _libraryRepository;

        public DeleteLibraryHandler(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public Task<bool> Handle(DeleteLibraryCommand request, CancellationToken cancellationToken)
        {
            return _libraryRepository.DeleteAsync(request.Library);
        }
    }
}
