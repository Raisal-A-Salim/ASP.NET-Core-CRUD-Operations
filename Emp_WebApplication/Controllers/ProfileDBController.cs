using Emp_WebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace Emp_WebApplication.Controllers
{
    public class ProfileDBController : Controller
    {
        EmpDB dbobj =new EmpDB();
        public IActionResult Profile_PageLoad(int id)
        {
            EmpCls emp = dbobj.ProfileDB(id);
            return View(emp);
        }
        public IActionResult Profile_ButtonClick(EmpCls clsobj) 
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string s = dbobj.UpdateDB(clsobj);
                    TempData["msg2"] = s;
                }
            }
            catch (Exception ex)
            {
                TempData["msg2"]= ex.Message.ToString();
            }
            return View("Profile_PageLoad");
        }
    }
}
