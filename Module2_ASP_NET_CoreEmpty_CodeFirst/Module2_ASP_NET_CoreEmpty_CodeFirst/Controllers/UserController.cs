using Microsoft.AspNetCore.Mvc;
using Module2_ASP_NET_CoreEmpty_CodeFirst.Models;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProccessRegister(User user)
        {
            if(!ModelState.IsValid)
                return View("Register");
            return Ok();
        }
    }
}
