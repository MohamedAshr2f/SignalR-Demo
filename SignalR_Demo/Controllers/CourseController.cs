using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalR_Demo.Models;

namespace SignalR_Demo.Controllers
{
    public class CourseController : Controller
    {
        public Context _context;
        private readonly IHubContext<CourseHub> _hubContext;
        public CourseController(Context context, IHubContext<CourseHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        public IActionResult Index()
        {
            var courses = _context.courses.ToList();
            return View(courses);
        }
        // GET: Create
        public ActionResult Create()
        {
            return View("add");
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Courses course)
        {
            if (ModelState.IsValid)
            {
                _context.courses.Add(course);
                var tt = _context.SaveChangesAsync();

                // Broadcast the new course to ALL connected clients on Index
                var ss = _hubContext.Clients.All.SendAsync("CourseAdded", course.Id, course.Name, course.Description);
                await Task.WhenAll(tt, ss);
                return RedirectToAction("Index");
            }

            return View(course);
        }
    }
}
