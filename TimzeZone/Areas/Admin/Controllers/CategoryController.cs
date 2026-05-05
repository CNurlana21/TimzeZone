using Microsoft.AspNetCore.Mvc;

namespace TimzeZone.Areas.Admin.Controllers
{
    public class CategoryController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
