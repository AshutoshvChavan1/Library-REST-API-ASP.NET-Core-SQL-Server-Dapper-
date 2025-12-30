using LibraryApiWithDapper.DTOs;
using LibraryApiWithDapper.Repositorie;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApiWithDapper.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;

        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repository.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateDto book)
        {
            await _repository.CreateAsync(book);
            return Ok("Book created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, BookUpdateDto book)
        {
            await _repository.UpdateAsync(id, book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
