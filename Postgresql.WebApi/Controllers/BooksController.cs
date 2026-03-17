using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Postgresql.DataAccess.Services;
using Postgresql.Shared.Models;

namespace Postgresql.WebApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IBooksServices _booksService;
        public BooksController(IMapper mapper, IBooksServices booksService)
        {
            _mapper = mapper;
            _booksService = booksService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type= typeof(List<BookResponseDto>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _booksService.GetBooksAsync();
            var bookDtos = _mapper.Map<IEnumerable<BookResponseDto>>(books);
            return Ok(bookDtos);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(statusCode: StatusCodes.Status200OK, Type = typeof(BookResponseDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBookByIdAsync([FromRoute] int id)
        {
            var book = await _booksService.GetBookByIdAsync(id);
            var bookDto = _mapper.Map<BookResponseDto>(book);
            return Ok(bookDto);
        }
    }
}
