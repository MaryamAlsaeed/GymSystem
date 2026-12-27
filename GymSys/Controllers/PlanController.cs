using GymSys.DbContexts;
using GymSys.Models;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Text;

namespace GymSys.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext();

        public async Task<IActionResult> Index2() 
        {                            
            var plans = await dbContext.To
        }

        public IActionResult Index() //First search in Plan folder (Index.cshtml)
        {                            // then search in shared (Shared/Index.cshtml)

            

            List<Plan> plans = 
            [
                new Plan { Id = 1, Name = "Basic", Duration = 30, Price = 50 },
                new Plan { Id = 2, Name = "Standard", Duration = 90, Price = 120 },
                new Plan { Id = 3, Name = "Premium", Duration = 180, Price = 200 }
            ];
            return View(plans);
        }
    }
}
