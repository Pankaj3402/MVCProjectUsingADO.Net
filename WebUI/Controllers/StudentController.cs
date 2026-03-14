using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentBL _bl;

        public StudentController(IStudentBL bl)
        {
            _bl = bl;
        }

        // LIST
        public IActionResult Index()
        {
            var students = _bl.GetAll();
            return View(students);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentModel model)
        {
            if (ModelState.IsValid)
            {
                _bl.Create(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var student = _bl.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudentModel model)
        {
            if (ModelState.IsValid)
            {
                _bl.Update(model);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var student = _bl.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _bl.Delete(id);
            return RedirectToAction("Index");
        }



        public IActionResult Details(int id)
        {
            var student = _bl.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }
    }
}