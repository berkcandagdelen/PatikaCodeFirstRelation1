using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatikaApi.Data;
using PatikaApi.Models;

namespace PatikaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly PatikaSecondDbContext _db;
    public PostsController(PatikaSecondDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Posts.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _db.Posts.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("by-user/{userId:int}")]
    public async Task<IActionResult> GetByUser(int userId) =>
        Ok(await _db.Posts.Where(p => p.UserId == userId).AsNoTracking().ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Post post)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == post.UserId))
            return BadRequest("UserId not found.");

        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = post.Id }, post);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Post dto)
    {
        if (id != dto.Id) return BadRequest();
        var exists = await _db.Posts.AnyAsync(x => x.Id == id);
        if (!exists) return NotFound();
        _db.Entry(dto).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Posts.FindAsync(id);
        if (p is null) return NotFound();
        _db.Posts.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
