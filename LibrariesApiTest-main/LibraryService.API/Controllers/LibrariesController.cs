using System.Threading.Tasks;
using LibraryService.Application.DTOs;
using LibraryService.Application.Features.Libraries.Create;
using LibraryService.Application.Features.Libraries.GetAll;
using LibraryService.Application.Features.Libraries.GetById;
using LibraryService.Application.Features.Libraries.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LibrariesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _mediator.Send(new GetAllLibrariesQuery());
            return Ok(libraries);
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var library = await _mediator.Send(new GetLibraryByIdQuery(libraryId));
            if (library == null)
                return NotFound();
            return Ok(library);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LibraryForm form)
        {
            var created = await _mediator.Send(new CreateLibraryCommand(form.Name, form.Location));
            return Ok(created);
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, LibraryForm form)
        {
            var updated = await _mediator.Send(new UpdateLibraryCommand(libraryId, form.Name, form.Location));
            if (!updated)
                return NotFound();
            return NoContent();
        }

        // Implement the DELETE method below
    }
}
