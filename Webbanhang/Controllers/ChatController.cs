using Microsoft.AspNetCore.Mvc;

namespace Webbanhang.Controllers
{
    public class ChatController : Controller
    {
        // GET: Chat/Index
        public IActionResult Index()
        {
            // Trả về view chat
            return View();
        }
    }
}