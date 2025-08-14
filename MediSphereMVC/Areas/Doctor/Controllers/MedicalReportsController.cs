 
namespace MediSphereMVC.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class MedicalReportsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicalReportsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // عرض جميع التقارير الطبية
        public IActionResult Index()
        {
            var reports = _unitOfWork.medicalReport.GetAll(includeProperties: "Patient");
            return View(reports);
        }

        // عرض نموذج إضافة أو تعديل تقرير طبي
        public IActionResult Upsert(int? id)
        {
            MedicalReport report = new MedicalReport();

            if (id == null || id == 0)
            {
                // Create mode
                return View(report);
            }
            else
            {
                // Edit mode
                report = _unitOfWork.medicalReport.Get(u => u.Id == id);
                if (report == null)
                {
                    return NotFound();
                }
                return View(report);
            }
        }

        // تنفيذ عملية الإضافة أو التعديل
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(MedicalReport report)
        {
            if (ModelState.IsValid)
            {
                if (report.Id == 0)
                {
                    // Create
                    _unitOfWork.medicalReport.Add(report);
                    TempData["success"] = "Medical report created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.medicalReport.Update(report);
                    TempData["success"] = "Medical report updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(report);
        }

        // تنفيذ عملية الحذف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var report = _unitOfWork.medicalReport.Get(u => u.Id == id);
            if (report == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.medicalReport.Remove(report);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Medical report deleted successfully!" });
        }
    }
}
