 

namespace MediSphereMVC.Areas.Nurses.Controllers
{
    [Area("Nurses")]
    [Authorize(Roles = SD.Role_Nurse)]
    public class AttendanceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var attendanceRecords = _unitOfWork.attendance.GetAll(includeProperties: "Employee");
            return View(attendanceRecords);
        }

        public IActionResult Details(int id)
        {
            var attendance = _unitOfWork.attendance.Get(u => u.Id == id, includeProperties: "Employee");
            if (attendance == null)
            {
                return NotFound();
            }
            return View(attendance);
        }

        public IActionResult Upsert(int? id)
        {
            var attendance = id == null || id == 0
                ? new Attendance()
                : _unitOfWork.attendance.Get(u => u.Id == id);

            if (attendance == null && id != 0)
            {
                return NotFound();
            }

            var employees = _unitOfWork.employee.GetAll();
            ViewBag.EmployeeList = employees;

            return View(attendance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                if (attendance.Id == 0)
                {
                    _unitOfWork.attendance.Add(attendance);
                    TempData["success"] = "Attendance record created successfully!";
                }
                else
                {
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
