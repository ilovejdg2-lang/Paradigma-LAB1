using System.Linq;
using System.Threading.Tasks;
using LibraryService.Application.DTOs;
using LibraryService.Application.Interfaces;
using LibraryService.Application.Mapping;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibrariesService _librariesService;

        public LibrariesController(ILibrariesService librariesService)
        {
            _librariesService = librariesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _librariesService.Get(null);
            var forms = libraries.Select(LibraryMapper.ToForm);
            return Ok(forms);
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var library = (await _librariesService.Get(new[] { libraryId })).FirstOrDefault();
            if (library == null)
                return NotFound();
            return Ok(LibraryMapper.ToForm(library));
        }

        [HttpPost]
        public async Task<IActionResult> Add(LibraryForm form)
        {
            var library = LibraryMapper.ToEntity(form);
            await _librariesService.Add(library!);
            return Ok(LibraryMapper.ToForm(library));
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, LibraryForm form)
        {
            var existingLibrary = (await _librariesService.Get(new[] { libraryId })).FirstOrDefault();
            if (existingLibrary == null)
                return NotFound();

            var library = LibraryMapper.ToEntity(form)!;
            library.Id = libraryId;
            await _librariesService.Update(library);
            return NoContent();
        }

        // Implement the DELETE method below
    }
}
