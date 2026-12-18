using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_New_Proj.Models;

public class EmployeeController : Controller
{
    private IData_Base_Service? dbservice;
    public EmployeeController(IData_Base_Service dbservice)
    {
        this.dbservice=dbservice;
    }
    public Employee AddEmp(Employee employee)
    {
        dbservice?.AddEmployee(employee);
        return employee;
    }
    public Employee? DeleteEmp(int id)
    {
        return dbservice?.Delete(id);
    }
    public IActionResult? GetAllEmp([FromServices]IData_Base_Service es)
    {
        var model = es?.Get_All_Employees();
        return Json(model);
    }
    public IActionResult GetId(int id,[FromServices]IData_Base_Service es)
    {
        var Id = es?.Get_By_Id(id);
        return Json(Id);
    }
    public ActionResult DisplayView()
    {
        return View();
    }
    public ActionResult Dispview()
    {
        return View();
    }
    public ActionResult Edit(int id)
    {
        var model = dbservice.Get_By_Id(id);
        if(model == null)
        {
            // return View("Errorpage",id);
            throw new Exception("Error...");
        }
        IEnumerable<Department>DepartmentName = dbservice.GetAllDepartment();
        ViewData["DepartmentId"] = new SelectList(DepartmentName,"DepartmentId","DepartmentName",model.DepartmentId);
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(Employee employee)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var model = dbservice.Update(employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        IEnumerable<Department>DepartmentName = dbservice.GetAllDepartment();
        ViewData["DepartmentId"] = new SelectList(DepartmentName,"DepartmentId","DepartmentName",employee.DepartmentId);
        return View();
    }
    // public ActionResult DisplayId()
    // {
    //     return View(GetId);
    // }
    public ActionResult Index()
    {
        var model = dbservice?.Get_All_Employees();
        return View(model);
    }
    public ActionResult Details(int id)
    {
        var model = dbservice?.Get_By_Id(id);
        if(model == null)
        {
            Response.StatusCode = 404;
            return View("Error",new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
        return View(model);
    }
    // create 
    public ActionResult Create()
    {
        IEnumerable<Department>DepartmentName=dbservice?.GetAllDepartment();
        ViewBag.abc = new SelectList(DepartmentName,"DepartmentId","DepartmentName");
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(Employee employee)
    {
        IEnumerable<Department>DepartmentName = dbservice?.GetAllDepartment();
        if (ModelState.IsValid)
        {
            var model = dbservice?.AddEmployee(employee);
            return RedirectToAction(nameof(Index));
        }
        ViewData["abc"] = new SelectList(DepartmentName,"DepartmentId","DepartmentName");
        return View();
    }
    public ActionResult Delete(int id)
    {
        var model = dbservice.Get_By_Id(id);
        if(model == null)
        {
            return NotFound();
        }
        return View(model);
    }
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult Deletedata(int id)
    {
        try
        {
            var model = dbservice.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }
}