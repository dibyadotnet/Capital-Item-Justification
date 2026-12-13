using Microsoft.AspNetCore.Mvc;

namespace Capital_Item_Justification.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Error()
        {
            return View();
        }
        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            ViewBag.StatusCode = statusCode;

            return View("Error");
        }
    }
}
