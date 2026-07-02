using mvcloginform.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvcloginform.Controllers
{
    public class loginController : Controller
    {
        // GET: login
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(login model)
        {
            if(ModelState.IsValid)
            {
                if(model.name=="sandeep" && model.password=="123")
                {
                    ViewBag.message="log in sucesss";

                }
                else 
                    {
                    ViewBag.message = "log in failed";

                }
            }
            return View(model);
        }
    }
}