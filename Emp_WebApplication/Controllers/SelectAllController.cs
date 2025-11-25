using Emp_WebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace Emp_WebApplication.Controllers
{
    public class SelectAllController : Controller
    {
        EmpDB dbobj = new EmpDB();
        public IActionResult Select_PageLoad()
        {
            //List<EmpCls> getlist = dbobj.SelectDB();
            //return View(getlist);

            List<EmpCls> employess = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                var postTask = client.GetAsync("GetAll");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<List<EmpCls>>();
                    readTask.Wait();
                    employess = readTask.Result;
                }
            }
            return View(employess);
        }
        public IActionResult Delete_Click(int id)
        {
            using(var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                var postTask = client.DeleteAsync($"Delete/{id}");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Select_PageLoad");
                }
                return RedirectToAction("Select_PageLoad");
            }
        }
        public IActionResult Details_Click(int id)
        {
            EmpCls employee = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                var postTask = client.GetAsync($"GetWithID/{id}");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<EmpCls>();
                    readTask.Wait();
                    employee = readTask.Result;
                }
                else
                {
                    employee = new EmpCls();
                }
            }
            return View(employee);
        }
        public IActionResult Edit_Click(int id)
        {
            EmpCls employee = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                var postTask = client.GetAsync($"GetWithID/{id}");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<EmpCls>();
                    readTask.Wait();
                    employee = readTask.Result;
                }
                else
                {
                    employee = new EmpCls();
                }
            }
            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit_ClickN(EmpCls employee)
        {
            if(ModelState.IsValid)
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5041/Emp/");
                    var postTask = client.PutAsJsonAsync($"Update/{employee.Id}",employee);
                    postTask.Wait();
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Select_PageLoad");
                    }
                }
            }
            return View();
        }
    }
}
