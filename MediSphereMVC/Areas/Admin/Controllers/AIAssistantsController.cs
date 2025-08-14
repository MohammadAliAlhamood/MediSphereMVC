namespace MediSphereMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin)]
    public class AIAssistantsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public AIAssistantsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var aiAssistants = _unitOfWork.aIAssistant.GetAll(includeProperties: "Patient");
            return View(aiAssistants);
        }
        public IActionResult Upsert(int? id)
        {
            AIAssistant aiAssistant = new AIAssistant();
            if (id == null || id == 0)
            {
                // Create mode
                return View(aiAssistant);
            }
            else
            {
                // Edit mode
                aiAssistant = _unitOfWork.aIAssistant.Get(u => u.Id == id);
                if (aiAssistant == null)
                {
                    return NotFound();
                }
                return View(aiAssistant);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(AIAssistant aiAssistant)
        {
            if (ModelState.IsValid)
            {
                if (aiAssistant.Id == 0)
                {
                    // Create
                    _unitOfWork.aIAssistant.Add(aiAssistant);
                    TempData["success"] = "AI Assistant created successfully!";
                }
                else
                {
                    // Update
                    _unitOfWork.aIAssistant.Update(aiAssistant);
                    TempData["success"] = "AI Assistant updated successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(aiAssistant);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var aiAssistant = _unitOfWork.aIAssistant.Get(u => u.Id == id);
            if (aiAssistant == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.aIAssistant.Remove(aiAssistant);
            _unitOfWork.Save();
            return Json(new { success = true, message = "AI Assistant deleted successfully!" });
        }
    }
}
