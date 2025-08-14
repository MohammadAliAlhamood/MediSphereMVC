using Microsoft.AspNetCore.Mvc;

namespace MediSphere.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        // الصفحة الرئيسية للـ Customer
        public IActionResult Index()
        {
            return View();
        }

        // Action لتلقي طلبات بوت الشات
        [HttpPost]
        public JsonResult ChatBotResponse(string userMessage)
        {
            string botResponse = GenerateBotResponse(userMessage);
            return Json(new { message = botResponse });
        }

        // منطق توليد الردود
        private string GenerateBotResponse(string userMessage)
        {
            if (string.IsNullOrEmpty(userMessage))
                return "مرحباً! أنا بوت MediSphere. كيف يمكنني مساعدتك اليوم؟";

            switch (userMessage.ToLower())
            {
                case "ما هو mediSphere؟":
                    return "MediSphere هو تطبيق لإدارة المواعيد الطبية، المرضى، الأدوية، والتقارير الطبية. يهدف إلى تسهيل إدارة المرافق الطبية.";
                case "ما هي أدوار التطبيق؟":
                    return @"MediSphere يتضمن الأدوار التالية:
1. **Admin:** لإدارة كافة الأقسام (الموظفين، المواعيد، الأدوية، إلخ).
2. **Doctor:** للوصول إلى التقارير الطبية، المرضى، والوصفات الطبية.
3. **Nurse:** لإدارة المواعيد والحضور وتوزيع الأدوية.
4. **Patient:** لعرض ملف المريض الشخصي، المواعيد، والتقارير الطبية.";
                case "كيف يمكنني حجز موعد؟":
                    return "يمكنك حجز موعد من خلال تسجيل الدخول بحساب المريض والانتقال إلى قسم المواعيد.";
                case "ما هو دور المدير؟":
                    return "دور المدير (Admin) يشمل إدارة جميع الأجزاء الحيوية للنظام مثل الموظفين، المواعيد، والتقارير.";
                default:
                    return "عذراً، لم أفهم سؤالك. هل يمكنني مساعدتك بشيء آخر؟";
            }
        }
    }
}
