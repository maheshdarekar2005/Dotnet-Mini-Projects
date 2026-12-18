using MVCDI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
namespace FirstCoreMVCWebApplication.Controllers
{
    public class EmployeeController : Controller
    {
        //Create a reference variable of IStudentRepository
        private readonly IEmpService _repository = null;
        //Initialize the variable through constructor
        public EmployeeController(IEmpService repository)
        {
            _repository = repository;
        }
        public JsonResult Index()
        {
            IEnumerable<Employee> allEmployeeDetails = _repository.GetAllEmployee();
            return Json(allEmployeeDetails);
        }
        public JsonResult GetEmployeeDetails(int Id)
        {
            Employee? employeeDetails = _repository.GetEmployee(Id);
            return Json(employeeDetails);
        }
    }
}
