using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("Book")]
public class BookController : ControllerBase
{
    private IBookService bookService;
    public BookController(IBookService bookService)
    {
        this.bookService=bookService;
    }
    [HttpGet("getall")]
    public async Task<ActionResult> Getallbook()
    {
        var obj = await bookService.GetAllAsync();
        return Ok(obj);
    }
    [HttpGet("getbyid/{id}")]
    public async Task<ActionResult> getbyId(int id)
    {
        var ids = await bookService.GetByIdAsync(id);
        if(ids != null)
        {
            return Ok(ids);
        }
        return NotFound("Id not Found");
    }
    [HttpDelete("Delete/{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var obj = await bookService.GetByIdAsync(id);
        if(obj != null)
        {
            var obj1 = await bookService.DeleteAsync(id);
            return Ok(obj1);
        }
        return NotFound("Id not Found");
    }
    [HttpPost("create")]
    public async Task<ActionResult> Create(Book book)
    {
        if(book != null)
        {
            var obj = await bookService.AddAsync(book);
            return CreatedAtAction(
                nameof(getbyId),
                new{id = book.BookId},
                book
            );
        }
        return BadRequest();
    }
    [HttpPut("Update/{id}")]
    public async Task<ActionResult> updaterecord(int id,Book updateBook)
    {
        if(id != updateBook.BookId)
        {
            return BadRequest("Id not matched");
        }
        var obj = await bookService.GetByIdAsync(id);
        if(obj != null)
        {
            var obj1 = await bookService.UpdateAsync(id,updateBook);
            return Ok(obj1);
        }
        return NotFound("Book not found");
    }
}