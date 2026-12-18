using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("Customer")]
public class CustomerController : ControllerBase
{
    private ICustomerRepository customerRepository;
    public CustomerController(ICustomerRepository customerRepository)
    {
        this.customerRepository=customerRepository;
    }
    [HttpGet("getall")]
    public IActionResult getAllcust()
    {
        var obj = customerRepository.GetAll();
        if(obj!= null)
        {
            return Ok(obj);
        }
        return NotFound("Customers not found");
    }
    [HttpPost("create")]
    public IActionResult addcust(Customer customer)
    {
        var obj = customerRepository.Create(customer);
        if(obj != null)
        {
            return CreatedAtAction(nameof(getById),new{id = obj.Id},obj);
        }
        return BadRequest("Failed to add the customer");
    }
    [HttpGet("getbyid/{id}")]
    public IActionResult getById(int id)
    {
        var obj = customerRepository.GetId(id);
        if(obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Id not found");
    }
    [HttpDelete("delete/{id}")]
    public IActionResult delete(int id)
    {
        var obj = customerRepository.GetId(id);
        if(obj != null)
        {
            customerRepository.Delete(id);
            return Ok(obj);
        }
        return BadRequest("Employee not exists");
    }
    [HttpPut("update/{id}")]
    public IActionResult update(int id,Customer customer)
    {
        
        var obj = customerRepository.GetId(id);
        if(obj != null)
        {
            var up = customerRepository.Update(id,customer);
            return Ok(up);
        }
        return BadRequest("Employee not found to update");
    }
}