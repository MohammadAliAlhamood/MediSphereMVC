namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class PrescriptionsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PrescriptionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var prescriptions = _unitOfWork.prescription.GetAll(includeProperties: "Patient");
            return View(prescriptions);
        }

        public IActionResult Upsert(int? id)
        {
            Prescription prescription = new Prescription();
            var patients = _unitOfWork.patient.GetAll();
            ViewBag.PatientList = patients;

            if (id == null || id == 0)
            {
                // Create mode
                return View(prescription);
            }
            else
            {
                // Edit mode
                prescription = _unitOfWork.prescription.Get(u => u.Id == id, includeProperties: "PrescriptionItems");
                if (prescription == null)
                {
                    return NotFound();
                }
                return View(prescription);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                if (prescription.Id == 0)
                {
                    // Create
                    _unitOfWork.prescription.Add(prescription);
                    TempData["success"] = "Prescription created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.prescription.Update(prescription);
                    TempData["success"] = "Prescription updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            var patients = _unitOfWork.patient.GetAll();
            ViewBag.PatientList = patients;
            return View(prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var prescription = _unitOfWork.prescription.Get(u => u.Id == id);
            if (prescription == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.prescription.Remove(prescription);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Prescription deleted successfully!" });
        }
    }
}