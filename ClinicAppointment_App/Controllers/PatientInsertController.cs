using ClinicAppointment_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment_App.Controllers
{
    public class PatientInsertController : Controller
    {
        ClinicDB dbobj = new ClinicDB();
        public IActionResult PatientInsertIndex()
        {
            return View();
        }
        public IActionResult PatientInsertClick(Patient objcls)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int reg_id = 0;
                    int max_reg_id = dbobj.getmaxregid();
                    if (max_reg_id == 0)
                    {
                        reg_id = 1;
                    }
                    else
                    {
                        reg_id = max_reg_id + 1;
                    }
                    objcls.Patient_Id = reg_id;
                    objcls.Patient_status = "Active";
                    string pat_Result = dbobj.insertPatient(objcls);

                    if (pat_Result == "Record inserted successfully")
                    {
                        // Insert Login
                        string loginResult = dbobj.insertLogin(reg_id, objcls.una, objcls.pw, "Patient");
                        TempData["Message"] = loginResult;
                    }
                    else
                    {
                        TempData["Message"] = pat_Result;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("PatientInsertIndex");
        }
            
    }
}
    
