using Microsoft.AspNetCore.Mvc;
using MediSphereMVC.DataAccess.Repository.IRepository;
 

namespace MediSphereMVC.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class PatientsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // عرض قائمة المرضى
        public IActionResult Index()
        {
            var patients = _unitOfWork.patient.GetAll();
            return View(patients);
        }

        // عرض تفاصيل المريض
        public IActionResult Details(int id)
        {
            var patient = _unitOfWork.patient.Get(u => u.Id == id, includeProperties: "Appointments,MedicalReports");
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // إنشاء أو تعديل بيانات مريض
        public IActionResult Upsert(int? id)
        {
            var patient = id == null || id == 0
                ? new MediSphere.Models.PatientManagement.Patient()
                : _unitOfWork.patient.Get(u => u.Id == id);

            if (patient == null && id != 0)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(MediSphere.Models.PatientManagement.Patient patient)
        {
            if (ModelState.IsValid)
            {
                if (patient.Id == 0)
                {
                    _unitOfWork.patient.Add(patient);
                    TempData["success"] = "Patient created successfully!";
                }
                else
                {
                    _unitOfWork.patient.Update(patient);
                    TempData["success"] = "Patient updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // حذف مريض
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
