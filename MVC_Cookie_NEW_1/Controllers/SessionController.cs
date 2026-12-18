using Microsoft.AspNetCore.Mvc;
using MVC_Cookie_NEW_1.Models;

namespace MVC_Cookie_NEW_1.Controllers
{
    public class SessionController : Controller
    {
        const string SessionName = "_Name";
        const string SessionAge = "_Age";
        public IActionResult Index()
        {
            HttpContext.Session.SetString(SessionName, "Dac");
            HttpContext.Session.SetInt32(SessionAge, 24);
            return View();
        }
        public IActionResult About()
        {
            ViewBag.Name = HttpContext.Session.GetString(SessionName);
            ViewBag.Age = HttpContext.Session.GetInt32(SessionAge);
            ViewData["Message"] = "Asp.Net Core!!!";
           
            return View();
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(UserLogin Userdata)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (Userdata.Email == "vita@cdac.in")
                    {
                        HttpContext.Session.SetString(SessionName,Userdata.Email);
                        return RedirectToAction("Privacy", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "Not a Valid Email");
                        return View(Userdata);
                    }
                }
                else
                {
                    return View();
                }
            }
            catch
            {
                return View(Userdata);
            }
        }
        public ActionResult Delete()
        {
            HttpContext.Session.Remove(SessionName);
            return RedirectToAction("Create");
        }
        public ActionResult DeleteData()
        {
            HttpContext.Session.Remove(SessionName);
            return RedirectToAction(nameof(Create));
        }
    }
}
