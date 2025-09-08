using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Data;
using Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Controllers
{
    [ApiController]
    [Route("api/notes")]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public NotesController(ApplicationDbContext db) { _db = db; }
        private int GetUserId() => int.Parse(User.FindFirst("userId")?.Value);
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NoteDto dto)
        {
            var note = new Note { Title = dto.Title, Content = dto.Content, UserId = GetUserId() };
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Note added successfully.", noteId = note.Id });
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var notes = await _db.Notes.Where(n => n.UserId == GetUserId()).ToListAsync();
            return Ok(notes);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NoteDto dto)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note == null || note.UserId != GetUserId()) return NotFound();
            note.Title = dto.Title;
            note.Content = dto.Content;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Note updated successfully." });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note == null || note.UserId != GetUserId()) return NotFound();
            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Note deleted successfully." });
        }
    }
    public class NoteDto { public string Title { get; set; } public string Content { get; set; } }
}
