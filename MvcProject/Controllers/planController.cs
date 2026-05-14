using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcProject.Configurations;
using MvcProject.DbContexts;

namespace MvcProject.Controllers
{
    public class PlansController(GYMDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            List<Models.Plan> plans = await _context.Plans.ToListAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(x => x.Id == id);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id)
        {
            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
            if (plan != null)
            {
                plan.IsActive = !plan.IsActive;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}


