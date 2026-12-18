using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("Employee")]
public class EmployeeController : ControllerBase
{
    private IEmployeeService employeeService;
    public EmployeeController(IEmployeeService employeeService)
    {
        this.employeeService=employeeService;
    }
    [HttpGet("getall")]
    public IActionResult getallEmp()
    {
        var obj = employeeService.GetAllEmployees();
        if(obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Cannot get Employess");
    }
    [HttpGet("getbyid/{id}")]
    public IActionResult getbyid(int id)
    {
        var obj = employeeService.GetById(id);
        if(obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Cannot get Employee by id");
    }
    [HttpDelete("delete/{id}")]
    public IActionResult delete(int id)
    {
        var obj = employeeService.Delete(id);
        if (obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Failed to delete");
    }
    [HttpPut("update/{id}")]
    public IActionResult update(int id,Employee employee)
    {
        var obj = employeeService.Update(id,employee);
        if (obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Cannot uodate them employee");
    }
    [HttpPost("add")]
    public IActionResult create(Employee employee)
    {
        var obj = employeeService.Create(employee);
        if(obj != null)
        {
            return CreatedAtAction(
                nameof(getbyid),
                new{id = employee.Id},
                obj
            );
        }
        return BadRequest("Failed to create");
    }
}