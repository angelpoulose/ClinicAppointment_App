using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment_App.Controllers
{
    public class DoctorHomeController : Controller
    {
        public IActionResult DoctorHomeIndex()
        {
            return View();
        }
    }
}
