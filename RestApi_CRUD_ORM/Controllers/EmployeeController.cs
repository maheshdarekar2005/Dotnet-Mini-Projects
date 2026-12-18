using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
[ApiController]
[Route("Employee")]
public class EmployeeController : ControllerBase
{
    IEmployeeService employeeService;
    public EmployeeController(IEmployeeService employeeService)
    {
        this.employeeService = employeeService;
    }
    [HttpGet("getall")]
    // [Authorize]
    public IActionResult getallemp()
    {
        var obj = employeeService.getAllEmployee();
        return Ok(obj);
    }
    [HttpGet("getbyid/{id}")]
    public IActionResult getId(int id)
    {
        var obj = employeeService.GetEmployee(id);
        return Ok(obj);
    }
    [HttpPost("add")]
    public IActionResult create(Employee employee)
    {
        var obj = employeeService.Add(employee);
        return CreatedAtAction(nameof(getId),new { id = employee.EmployeeId }, employee);
    }
    [HttpPut("update/{id}")]
    public IActionResult update(int id, Employee employee)
    {
        if (id != employee.EmployeeId)
        {
            return BadRequest("ID Doesnt match");
        }
        var obj = employeeService.GetEmployee(id);
        if (obj != null)
        {
            employeeService.Update(id, employee);
            return Ok(employee);
        }
        return NoContent();
    }
    [HttpDelete("Delete/{id}")]
    public IActionResult delete(int id)
    {
        var obj = employeeService.Delete(id);
        return Ok(obj);
    }
    [HttpGet("getdept")]
    public IActionResult getdepartment()
    {
        var obj = employeeService.getAllDepartment();
        return Ok(obj);
    }
}