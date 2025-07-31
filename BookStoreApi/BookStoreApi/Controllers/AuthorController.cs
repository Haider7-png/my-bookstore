
using BookStoreApi.DTO_s;

using BookStoreApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    private readonly BookStoreContext _context;

    public AuthorController(BookStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
    {
        var authors = await _context.Authors.ToListAsync();

        var result = authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            Name = a.Name,
            Bio = a.Bio
        });

        return Ok(result);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return NotFound();

        var dto = new AuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            Bio = author.Bio
        };

        return Ok(dto);
    }


    [HttpPost]
    public async Task<IActionResult> CreateAuthor(CreateAuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name,
            Bio = dto.Bio,
            Books = new List<Book>()
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return Ok(author.Id);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(int id, CreateAuthorDto dto)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return NotFound();

        author.Name = dto.Name;
        author.Bio = dto.Bio;

        await _context.SaveChangesAsync();
        return NoContent();
    }
    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return NotFound();

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
