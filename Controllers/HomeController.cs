using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IMS.Models;
using System.Diagnostics;

namespace IMS.Controllers
{
    //[Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // public IActionResult Index()
        // {
        //     return View();
        // }

        // public IActionResult Privacy()
        // {
        //     return View();
        // }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionDetials = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            ViewBag.ExceptionPath = exceptionDetials.Path;
            if(exceptionDetials.Error.InnerException == null)
            {
                ViewBag.ExceptionMessage = exceptionDetials.Error.Message;
            }
            else
            {
                ViewBag.ExceptionMessage = exceptionDetials.Error.InnerException.Message;
            }
            //ViewBag.ExceptionMessage = exceptionDetials.Error.InnerException.Message;
            ViewBag.Stacktrace = exceptionDetials.Error.StackTrace;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [Route("/Home/AllError/{code:int}")]
        public IActionResult AllError(int code)
        {
            //return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,ErrorMessage = $"Error Occured. Error code is {code}" });
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,ErrorMessage = $"No Related data was Found {code}" });
        }
    }
}