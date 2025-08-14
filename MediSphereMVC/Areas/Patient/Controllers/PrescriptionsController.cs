namespace MediSphereMVC.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = SD.Role_Patient)]
    public class PrescriptionsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PrescriptionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var prescriptions = _unitOfWork.prescription.GetAll(includeProperties: "Patient,PrescriptionItems");
            return View(prescriptions);
        }

        public IActionResult Details(int id)
        {
            var prescription = _unitOfWork.prescription.Get(u => u.Id == id, includeProperties: "PrescriptionItems,Patient");
            if (prescription == null)
            {
                return NotFound();
            }
            return View(prescription);
        }
    }
}