using Microsoft.AspNetCore.Mvc;
using BookAPI.Data;
using BookAPI.Models;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext db;

        public BooksController(AppDbContext context)
        {
            db = context;
        }

        // 🔍 SEARCH
        [HttpGet("search")]
        public IActionResult Search(string keyword = "")
        {
            var data = db.Books
                .Where(b => b.Title.Contains(keyword))
                .ToList();

            return Ok(data);
        }

        // ➕ ADD
        [HttpPost]
        public IActionResult Add([FromBody] Book book)
        {
            if (book == null)
                return BadRequest("Book NULL");

            db.Books.Add(book);
            db.SaveChanges();
            return Ok(book);
        }

        // ✏️ UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Book book)
        {
            var b = db.Books.Find(id);
            if (b == null) return NotFound();

            b.Title = book.Title;
            b.Author = book.Author;
            b.Image = book.Image;
            b.CategoryId = book.CategoryId;

            db.SaveChanges();
            return Ok(b);
        }

        // ❌ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var b = db.Books.Find(id);
            if (b == null) return NotFound();

            db.Books.Remove(b);
            db.SaveChanges();
            return Ok();
        }
    }
}