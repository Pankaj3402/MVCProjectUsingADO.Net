using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class StudentController : Controller
    {
        IStudentBL _bl;

        public StudentController(IStudentBL bl)
        {
            _bl = bl;
        }

        public IActionResult Index()
        {
            var students = _bl.GetAll();

            return View(students);
        }
    }
}
