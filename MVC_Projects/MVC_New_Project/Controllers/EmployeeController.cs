using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    public readonly IEmpService empService;
    public EmployeeController(IEmpService empService)
    {
        this.empService=empService;

    }
    public JsonResult Index()
    {
        var employees = empService.GetAllEmployees();
        return Json(employees);
    }
    public JsonResult Details(int id)
    {
        var emp = empService.GetById(id);
        if (emp != null)
        {
            return Json(emp);
        }
        else
        {
            return Json(new{error="Employee Not Found"});
        }
    }
}