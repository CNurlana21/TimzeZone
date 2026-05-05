using Microsoft.AspNetCore.Mvc;
using TimzeZone.Dal;

namespace TimzeZone.Controllers
{
    public class HomeController:Controller
    {
        private readonly AppDBContext _db;
        public HomeController(AppDBContext dbContext)
        {
            _db = dbContext;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
