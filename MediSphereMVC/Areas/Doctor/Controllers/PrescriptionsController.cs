using MediSphere.DataAccess.Repository.IRepository;
using MediSphere.Models.MedicationManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediSphereMVC.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = SD.Role_Doctor)]
    public class PrescriptionsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PrescriptionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // عرض جميع الوصفات الطبية
        public IActionResult Index()
        {
            var prescriptions = _unitOfWork.prescription.GetAll(includeProperties: "Patient,PrescriptionItems.Medication");
            return View(prescriptions);
        }

        // عرض نموذج إضافة أو تعديل وصفة طبية
        public IActionResult Upsert(int? id)
        {
            Prescription prescription = new Prescription();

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

        // تنفيذ الإضافة أو التعديل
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
            return View(prescription);
        }

        // تنفيذ الحذف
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
