namespace MediSphereMVC.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = SD.Role_Patient)]
    public class AppointmentsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var appointments = _unitOfWork.appointment.GetAll(includeProperties: "Patient");
            return View(appointments);
        }

        public IActionResult Upsert(int? id)
        {
            Appointment appointment = new Appointment();
            if (id == null || id == 0)
            {
                return View(appointment);
            }
            else
            {
                appointment = _unitOfWork.appointment.Get(u => u.Id == id);
                if (appointment == null)
                {
                    return NotFound();
                }
                return View(appointment);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                if (appointment.Id == 0)
                {
                    _unitOfWork.appointment.Add(appointment);
                    TempData["success"] = "Appointment created successfully!";
                }
                else
                {
                    _unitOfWork.appointment.Update(appointment);
                    TempData["success"] = "Appointment updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var appointment = _unitOfWork.appointment.Get(u => u.Id == id);
            if (appointment == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.appointment.Remove(appointment);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Appointment deleted successfully!" });
        }
    }
}