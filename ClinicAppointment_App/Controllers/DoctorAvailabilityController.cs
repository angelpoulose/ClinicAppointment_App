using ClinicAppointment_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment_App.Controllers
{
    public class DoctorAvailabilityController : Controller
    {
        ClinicDB db = new ClinicDB();

        // returns the logged-in doctor's id, or 0 if nobody (or a non-doctor) is logged in
        private int GetLoggedDoctorId()
        {
            string? type = HttpContext.Session.GetString("log_type");
            int? regId = HttpContext.Session.GetInt32("reg_id");
            if (type == "Doctor" && regId.HasValue)
                return regId.Value;
            return 0;
        }

        public IActionResult AvailabilityIndex()
        {
            int? docId = HttpContext.Session.GetInt32("reg_id");
            if (docId == 0)
                return RedirectToAction("LoginIndex", "Login");   // change to your login action

            DoctorAvailability model = new DoctorAvailability();
            model.Doc_Id = docId;
            model.Schedules = db.getSchedules(docId);
            model.TimeOffs = db.getTimeOffs(docId);
            return View(model);
        }

        [HttpPost]
        public IActionResult AddBlock(DoctorSchedule objcls)
        {
            int docId = GetLoggedDoctorId();
            if (docId == 0)
                return RedirectToAction("LoginIndex", "Login");

            try
            {
                objcls.Doc_Id = docId;   // always the logged-in doctor, never from the form

                if (objcls.DayOfWeek < 0 || objcls.DayOfWeek > 6)
                {
                    TempData["Message"] = "Invalid day";
                }
                else if (objcls.EndTime <= objcls.StartTime)
                {
                    TempData["Message"] = "End time must be after start time";
                }
                else if (objcls.SlotMinutes <= 0 || objcls.SlotMinutes > (objcls.EndTime - objcls.StartTime).TotalMinutes)
                {
                    TempData["Message"] = "Slot length must be more than 0 and fit inside the block";
                }
                else
                {
                    List<DoctorSchedule> existing = db.getSchedules(docId);
                    bool overlap = existing.Any(s => s.DayOfWeek == objcls.DayOfWeek
                                                  && objcls.StartTime < s.EndTime
                                                  && objcls.EndTime > s.StartTime);
                    if (overlap)
                        TempData["Message"] = "This block overlaps an existing block on the same day";
                    else
                        TempData["Message"] = db.insertSchedule(objcls);
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("AvailabilityIndex");
        }

        [HttpPost]
        public IActionResult RemoveBlock(int Schedule_Id)
        {
            int docId = GetLoggedDoctorId();
            if (docId == 0)
                return RedirectToAction("LoginIndex", "Login");

            try
            {
                TempData["Message"] = db.deleteSchedule(Schedule_Id, docId);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("AvailabilityIndex");
        }

        [HttpPost]
        public IActionResult AddTimeOff(TimeOff objcls)
        {
            int docId = GetLoggedDoctorId();
            if (docId == 0)
                return RedirectToAction("LoginIndex", "Login");

            try
            {
                objcls.Doc_Id = docId;

                if (objcls.EndDate.Date < objcls.StartDate.Date)
                    TempData["Message"] = "To date cannot be before from date";
                else { }
                TempData["Message"] = db.insertTimeOff(objcls);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("AvailabilityIndex");
        }

        [HttpPost]
        public IActionResult RemoveTimeOff(int TimeOff_Id)
        {
            int docId = GetLoggedDoctorId();
            if (docId == 0)
                return RedirectToAction("LoginIndex", "Login");

            try
            {
                TempData["Message"] = db.deleteTimeOff(TimeOff_Id, docId);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("AvailabilityIndex");
        }
    }
}
