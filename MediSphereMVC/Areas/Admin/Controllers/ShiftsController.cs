

namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ShiftsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ShiftsController> _logger;

        public ShiftsController(IUnitOfWork unitOfWork, ILogger<ShiftsController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var shifts = _unitOfWork.shiftRepository.GetAll(includeProperties: "Employee")
                .Select(s => new
                {
                    s.Id,
                    s.ShiftStart,
                    s.ShiftEnd,
                    s.Description
                }).ToList();
            return View(shifts);
        }

        public IActionResult Upsert(int? id)
        {
            Shift shift = new Shift();

            if (id == null || id == 0)
            {
                // Create mode
                return View(shift);
            }
            else
            {
                // Edit mode
                shift = _unitOfWork.shiftRepository.Get(u => u.Id == id, includeProperties: "Employee");
                if (shift == null)
                {
                    return NotFound();
                }
                return View(shift);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Shift shift)
        {
            if (ModelState.IsValid)
            {
                if (shift.Id == 0)
                {
                    // Create
                    _unitOfWork.shiftRepository.Add(shift);
                    TempData["success"] = "Shift created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.shiftRepository.Update(shift);
                    TempData["success"] = "Shift updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(shift);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var shift = _unitOfWork.shiftRepository.Get(u => u.Id == id);
            if (shift == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.shiftRepository.Remove(shift);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Shift deleted successfully!" });
        }
    }
}
