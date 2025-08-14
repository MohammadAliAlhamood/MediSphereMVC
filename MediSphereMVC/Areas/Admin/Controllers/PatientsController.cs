using MediSphere.Models.PatientManagement;
namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class PatientsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var patients = _unitOfWork.patient.GetAll();
            return View(patients);
        }

        public IActionResult Upsert(int? id)
        {
            var patient = new MediSphere.Models.PatientManagement.Patient();

            if (id == null || id == 0)
            {
                // Create mode
                return View(patient);
            }
            else
            {
                // Edit mode
                patient = _unitOfWork.patient.Get(u => u.Id == id);
                if (patient == null)
                {
                    return NotFound();
                }
                return View(patient);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(MediSphere.Models.PatientManagement.Patient patient)
        {
            if (ModelState.IsValid)
            {
                if (patient.Id == 0)
                {
                    // Create
                    _unitOfWork.patient.Add(patient);
                    TempData["success"] = "Patient created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.patient.Update(patient);
                    TempData["success"] = "Patient updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var patient = _unitOfWork.patient.Get(u => u.Id == id);
            if (patient == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.patient.Remove(patient);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Patient deleted successfully!" });
        }
    }
}