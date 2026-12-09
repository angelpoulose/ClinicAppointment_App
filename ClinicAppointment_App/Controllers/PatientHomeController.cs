using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment_App.Controllers
{
    public class PatientHomeController : Controller
    {
        public IActionResult PatientHomeIndex()
        {
            return View();
        }
    }
}
