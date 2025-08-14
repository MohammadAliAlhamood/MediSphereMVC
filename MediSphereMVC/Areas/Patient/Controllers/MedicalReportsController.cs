namespace MediSphereMVC.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = SD.Role_Patient)]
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

        public IActionResult Details(int id)
        {
            var medicalReport = _unitOfWork.medicalReport.Get(u => u.Id == id);
            if (medicalReport == null)
            {
                return NotFound();
            }
            return View(medicalReport);
        }
    }
}
