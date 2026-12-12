using ClinicAppointment_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment_App.Controllers
{
    public class LoginController : Controller
    {
        ClinicDB dbobj = new ClinicDB();
        public IActionResult LoginIndex()
        {
            return View();
        }
        public IActionResult loginClick(loginCls loginobj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string loginresult = dbobj.login(loginobj);
                    if (loginresult != "invalid login credentials")
                    {
                        int reg_id = Convert.ToInt32(loginresult);
                        HttpContext.Session.SetInt32("reg_id", reg_id);
                        //TempData["Message"] = "login successfull";
                        string log_type = dbobj.Getlog_type(reg_id);
                        HttpContext.Session.SetString("log_type", log_type);
                        if (log_type == "Doctor")
                        {
                            return RedirectToAction("DoctorHomeIndex", "DoctorHome");
                        }
                        else if(log_type=="Patient")
                        {
                            return RedirectToAction("PatientHomeIndex", "PatientHome");
                        }
                    }
                    else
                    {
                        TempData["Message"] = loginresult;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("LoginIndex");
        }
    }
}
