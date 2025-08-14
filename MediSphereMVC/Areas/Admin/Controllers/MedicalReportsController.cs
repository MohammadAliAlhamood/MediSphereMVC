namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class MedicalReportsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicalReportsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var medicalReports = _unitOfWork.medicalReport.GetAll(includeProperties: "Patient");
            return View(medicalReports);
        }

        public IActionResult Upsert(int? id)
        {
            MedicalReport medicalReport = new MedicalReport();
            var patients = _unitOfWork.patient.GetAll();
            ViewBag.PatientList = patients;

            if (id == null || id == 0)
            {
                // Create mode
                return View(medicalReport);
            }
            else
            {
                // Edit mode
                medicalReport = _unitOfWork.medicalReport.Get(u => u.Id == id);
                if (medicalReport == null)
                {
                    return NotFound();
                }
                return View(medicalReport);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(MedicalReport medicalReport)
        {
            if (ModelState.IsValid)
            {
                if (medicalReport.Id == 0)
                {
                    // Create
                    _unitOfWork.medicalReport.Add(medicalReport);
                    TempData["success"] = "Medical report created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.medicalReport.Update(medicalReport);
                    TempData["success"] = "Medical report updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            var patients = _unitOfWork.patient.GetAll();
            ViewBag.PatientList = patients;
            return View(medicalReport);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var medicalReport = _unitOfWork.medicalReport.Get(u => u.Id == id);
            if (medicalReport == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.medicalReport.Remove(medicalReport);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Medical report deleted successfully!" });
        }
    }
}
