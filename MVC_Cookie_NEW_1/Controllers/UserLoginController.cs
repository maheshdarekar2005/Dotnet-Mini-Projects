using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MVC_Cookie_NEW_1.Models;
using Newtonsoft.Json.Linq;
//using WebApplication2.Models;
namespace WebAppCookieslogin.Controllers
{
    public class UserLoginController : Controller
    {
        // GET: UserLoginController
        public ActionResult Index()
        {
            var email = Request.Cookies["Ukey"];
            var password = Request.Cookies["Pkey"];

            ViewBag.Email = email;
            ViewBag.Password = password;

            return View();
        }

        // GET: UserLoginController/Create
        public ActionResult Create()
        {
            UserLogin obj = new UserLogin();

            var email = Request.Cookies["Ukey"];
            var password = Request.Cookies["Pkey"];

            if (email != null && password != null)
            {
                obj.Email = email;
                obj.Password = password;
                obj.Remember = true;
            }

            return View(obj);
        }
        // POST: UserLoginController/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserLogin Userdata)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (Userdata.Remember == true)
                    {
                        CookieOptions options = new CookieOptions();
                        options.Expires = DateTime.Now.AddDays(7);
                        Response.Cookies.Append("Ukey", Userdata.Email, options);
                        Response.Cookies.Append("Pkey", Userdata.Password, options);
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete()
        {
            Response.Cookies.Delete("Ukey");
            Response.Cookies.Delete("Pkey");

            return RedirectToAction(nameof(Index));
        }
    }
}