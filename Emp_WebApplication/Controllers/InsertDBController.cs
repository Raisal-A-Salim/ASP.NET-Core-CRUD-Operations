using Microsoft.AspNetCore.Mvc;
using Emp_WebApplication.Models;

namespace Emp_WebApplication.Controllers
{
    public class InsertDBController : Controller
    {
        EmpDB dbobj = new EmpDB();
        public IActionResult Insert_PageLoad()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Insert_ButtonClick(EmpCls clsobj)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                var postTask=client.PostAsJsonAsync<EmpCls>("Insert",clsobj);
                postTask.Wait();
                var result=postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Select_PageLoad", "SelectAll");
                }
            }
            return RedirectToAction("Select_PageLoad", "SelectAll");

            //try
            //{
            //    if (ModelState.IsValid)
            //    {
            //        string msg = dbobj.InsertDB(clsobj);
            //        TempData["msg"] = msg;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    TempData["msg"]=ex.Message;
            //}
            //return View("Insert_PageLoad");
        }
    }
}
