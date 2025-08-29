using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolStudents.Data;
namespace SchoolStudents.Controllers
{
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var students = _context.Students.Include(e => e.Enrollments).ThenInclude(e => e.Course).ToList();
            if(students == null || students.Count == 0)
            {

                return NotFound();
            }
            return View(students);
        }

    }
}
