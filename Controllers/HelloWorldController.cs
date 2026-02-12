using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Chris.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // GET: /HelloWorld/
        //public string Index()
        //{
        //    return "This is my default action...";
        //}
        //// 
        //// GET: /HelloWorld/Welcome/ 
        public IActionResult Welcome(string name, int numTimes = 1)
        {
            ViewData["Message"] = "Hello " + name;
            ViewData["NumTimes"] = numTimes;

            //return HtmlEncoder.Default.Encode($"Hello {name}, NumTimes is: {numTimes}");
            return View();
        }
    }
}
