using Microsoft.AspNetCore.Mvc;

namespace MVC_Cookie_NEW_1.Controllers
{
    public class CookieController : Controller
    {
        public IActionResult Create()
        {
            string key = "DemoCookie";
            string value = DateTime.Now.ToString();

            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Append(key, value, options);
            return View();
        }

        public IActionResult Read()
        {
            string key = "DemoCookie";
            string value = Request.Cookies[key];

            ViewBag.CookieValue = value;

            return View();
        }
    }
}
