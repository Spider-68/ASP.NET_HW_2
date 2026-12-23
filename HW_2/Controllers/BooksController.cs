using HW_2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HW_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static List<Book> books = [
            new Book {Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book {Id=2, Title="Fahrenheit 451", Author="Ray Bradbury", Year=1953},
            new Book {Id=3, Title="The War of the Worlds", Author="Herbert George Wells", Year=1898 } 
        ];

        [HttpGet]
        public ActionResult Get()
        {
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public ActionResult GetId(int id)
        {
            Book? book = books.FirstOrDefault(t => t.Id == id);
            return book is not null ? Ok(book) : NotFound("Book Not Found");
        }

        [HttpGet("search")]
        public ActionResult Search(string? title, string? author)
        {
            if (title is null)
                return BadRequest("Need enter book name");
            IEnumerable<Book> book = [];
            if (author is null)
                book = books.Where(t => t.Title.Contains(title, StringComparison.CurrentCultureIgnoreCase));
            else
                book = books.Where(t => t.Title.Contains(title, StringComparison.CurrentCultureIgnoreCase) && t.Author.Contains(author, StringComparison.CurrentCultureIgnoreCase));
            return Ok(book);
        }

        [HttpPost]
        public ActionResult AddBook([FromBody] Book book)
        {
            if (book.Title.Trim() == "")
                return BadRequest("Назва книги обов'язкова");
            if (book.Author.Trim() == "")
                return BadRequest("Автор книги обов'язковий");
            if (book.Year < 1800 || book.Year > 2027)
                return BadRequest("Дата публікація має бути в розумних обмеженнях(1800-2027)");

            int id = books.Count() >=1 ? books.Max(t => t.Id) + 1: 1;
            book.Id = id;
            books.Add(book);
            return CreatedAtAction(nameof(GetId), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        public ActionResult UpdateBook(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest("ID книги не співпадає з параметром маршруту");
            Book? FBook = books.FirstOrDefault(t => t.Id == book.Id);
            if (FBook is not null)
            {
                if (book.Title.Trim() == "")
                    return BadRequest("Назва книги обов'язкова");
                if (book.Author.Trim() == "")
                    return BadRequest("Автор книги обов'язковий");
                if (book.Year < 1800 || book.Year > 2027)
                    return BadRequest("Дата публікація має бути в розумних обмеженнях(1800-2027)");
                FBook.Title = book.Title;
                FBook.Author = book.Author;
                FBook.Year = book.Year;
                return Ok(FBook);
            }
            else return NotFound("Книга не знайдена");
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeleteBook(int id)
        {
            Book? FBook = books.FirstOrDefault(t => t.Id == id);
            if (FBook is not null)
            {
                books.Remove(FBook);
                return NoContent();
            }
            return NotFound("Книгу не знайдено");
        }
    }
}
