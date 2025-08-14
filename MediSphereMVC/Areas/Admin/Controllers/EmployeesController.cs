namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class EmployeesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var employees = _unitOfWork.employee.GetAll();
            return View(employees);
        }

        public IActionResult Upsert(int? id)
        {
            Employee employee = new Employee();

            if (id == null || id == 0)
            {
                // Create mode
                return View(employee);
            }
            else
            {
                // Edit mode
                employee = _unitOfWork.employee.Get(u => u.Id == id);
                if (employee == null)
                {
                    return NotFound();
                }
                return View(employee);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Employee employee)
        {
            if (ModelState.IsValid)
            {
                if (employee.Id == 0)
                {
                    // Create
                    _unitOfWork.employee.Add(employee);
                    TempData["success"] = "Employee created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.employee.Update(employee);
                    TempData["success"] = "Employee updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var employee = _unitOfWork.employee.Get(u => u.Id == id);
            if (employee == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.employee.Remove(employee);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Employee deleted successfully!" });
        }
    }
}