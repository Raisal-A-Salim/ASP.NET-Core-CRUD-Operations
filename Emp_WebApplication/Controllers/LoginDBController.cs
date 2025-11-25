using Emp_WebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace Emp_WebApplication.Controllers
{
    public class LoginDBController : Controller
    {
        EmpDB dbobj = new EmpDB();
        public IActionResult Login_PageLoad()
        {
            return View();
        }
        public IActionResult Login_ButtonClick(EmpCls clsobj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int i = dbobj.LoginDB(clsobj);
                    if (i == 1)
                    {
                        //TempData["msg"] = "Success";
                        return RedirectToAction("Profile_PageLoad", "ProfileDB", new { id = clsobj.Id });
                    }
                    else
                    {
                        TempData["msg"] = "Invalid username and password";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View("Login_PageLoad");
        }
    }
}
