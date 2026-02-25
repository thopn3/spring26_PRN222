using Microsoft.AspNetCore.Mvc;
using Module2_ASP_NET_CoreEmpty_CodeFirst.Models;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View(); // ViewName phải trùng tên với Action
        }

        public async Task<IActionResult> HelloWorld()
        {
            return View("Hello"); // ViewName đặt tên là Hello
        }

        public async Task<IActionResult> GetData()
        {
            var dataModel = "Data from Database";
            return View("List", dataModel); // ViewName đặt là List và có dữ liệu từ model là dataModel
        }

        public async Task<IActionResult> GetDataFromModel()
        {
            var users = new List<User>
            {
                new User{Id=1, Name="Phạm Minh Hùng"},
                new User{Id=2, Name="Ngô Thị Hồng" }
            };

            return View("GetUser", users);
        }
    }
}
