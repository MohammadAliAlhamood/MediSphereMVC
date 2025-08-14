namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AttendanceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var attendances = _unitOfWork.attendance.GetAll(includeProperties: "Employee");
            return View(attendances);
        }

        public IActionResult Upsert(int? id)
        {
            Attendance attendance = new Attendance();
            var employees = _unitOfWork.employee.GetAll();
            ViewBag.EmployeeList = employees;

            if (id == null || id == 0)
            {
                // Create mode
                return View(attendance);
            }
            else
            {
                // Edit mode
                attendance = _unitOfWork.attendance.Get(u => u.Id == id);
                if (attendance == null)
                {
                    return NotFound();
                }
                return View(attendance);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                if (attendance.Id == 0)
                {
                    // Create
                    _unitOfWork.attendance.Add(attendance);
                    TempData["success"] = "Attendance record created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.attendance.Update(attendance);
                    TempData["success"] = "Attendance record updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            var employees = _unitOfWork.employee.GetAll();
            ViewBag.EmployeeList = employees;
            return View(attendance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var attendance = _unitOfWork.attendance.Get(u => u.Id == id);
            if (attendance == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.attendance.Remove(attendance);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Attendance record deleted successfully!" });
        }
    }
}