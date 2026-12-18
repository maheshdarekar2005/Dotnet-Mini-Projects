using Microsoft.AspNetCore.Mvc;

public class CustomerController : Controller
{
    private ICustomerService? customerService;
    public CustomerController(ICustomerService customerService)
    {
        this.customerService=customerService;
    }
    public ActionResult Index()
    {
        var alldata = customerService?.Get_All_Customers();
        return View(alldata);
    }
    public IActionResult? GetAllCustomer([FromServices] ICustomerService customerService)
    {
        var alldata = customerService.Get_All_Customers();
        return Json(alldata);
    }
} 