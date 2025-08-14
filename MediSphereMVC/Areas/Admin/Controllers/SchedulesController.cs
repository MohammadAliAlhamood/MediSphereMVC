using MediSphereMVC.Models.ViewModels;

namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class SchedulesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SchedulesController> _logger;

        public SchedulesController(IUnitOfWork unitOfWork, ILogger<SchedulesController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var schedules = _unitOfWork.scheduleEmployee.GetAll(includeProperties: "Employee")
                .Select(s => new ScheduleViewModel
                {
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    ShiftType = s.ShiftType
                }).ToList();

            return View(schedules);
        }

        public IActionResult Upsert(int? id)
        {
            Schedule schedule = new Schedule();

            if (id == null || id == 0)
            {
                // Create mode
                return View(schedule);
            }
            else
            {
                // Edit mode
                schedule = _unitOfWork.scheduleEmployee.Get(u => u.Id == id, includeProperties: "Employee");
                if (schedule == null)
                {
                    return NotFound();
                }
                return View(schedule);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                if (schedule.Id == 0)
                {
                    // Create
                    _unitOfWork.scheduleEmployee.Add(schedule);
                    TempData["success"] = "Schedule created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.scheduleEmployee.Update(schedule);
                    TempData["success"] = "Schedule updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var schedule = _unitOfWork.scheduleEmployee.Get(u => u.Id == id);
            if (schedule == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.scheduleEmployee.Remove(schedule);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Schedule deleted successfully!" });
        }
    }
}
