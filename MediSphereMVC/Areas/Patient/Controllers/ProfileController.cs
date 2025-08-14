namespace MediSphereMVC.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = SD.Role_Patient)]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var userId = User.Identity.Name;
            var patient = _unitOfWork.patient.Get(u => u.Email == userId, includeProperties: "Appointments,MedicalReports");
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        public IActionResult Edit()
        {
            var userId = User.Identity.Name;
            var patient = _unitOfWork.patient.Get(u => u.Email == userId);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MediSphere.Models.PatientManagement.Patient patient)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.patient.Update(patient);
                _unitOfWork.Save();
                TempData["success"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }
    }
}
