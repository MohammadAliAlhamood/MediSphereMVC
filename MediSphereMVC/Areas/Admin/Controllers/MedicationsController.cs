namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class MedicationsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicationsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var medications = _unitOfWork.medication.GetAll();
            return View(medications);
        }

        public IActionResult Upsert(int? id)
        {
            Medication medication = new Medication();

            if (id == null || id == 0)
            {
                // Create mode
                return View(medication);
            }
            else
            {
                // Edit mode
                medication = _unitOfWork.medication.Get(u => u.Id == id);
                if (medication == null)
                {
                    return NotFound();
                }
                return View(medication);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Medication medication)
        {
            if (ModelState.IsValid)
            {
                if (medication.Id == 0)
                {
                    // Create
                    _unitOfWork.medication.Add(medication);
                    TempData["success"] = "Medication created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.medication.Update(medication);
                    TempData["success"] = "Medication updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(medication);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var medication = _unitOfWork.medication.Get(u => u.Id == id);
            if (medication == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.medication.Remove(medication);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Medication deleted successfully!" });
        }
    }
}
