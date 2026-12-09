using ClinicAppointment_App.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Drawing;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace ClinicAppointment_App.Controllers
{
    public class DoctorInsertController : Controller
    {
        ClinicDB db = new ClinicDB();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DoctorInsertController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;

        }
        public List<checkboxlisthelper> QualificationData()
        {
            List<checkboxlisthelper> qualList = new List<checkboxlisthelper>
            {
                new checkboxlisthelper { Value = "MBBS", Text = "MBBS", IsChecked = false },
                new checkboxlisthelper { Value = "MD (Doctor of Medicine)", Text = "MD (Doctor of Medicine)", IsChecked = false },
                new checkboxlisthelper { Value = "MS (Master of Surgery)", Text = "MS (Master of Surgery)", IsChecked = false },
                new checkboxlisthelper { Value = "DNB (Diplomate of National Board)", Text = "DNB (Diplomate of National Board)", IsChecked = false },
                new checkboxlisthelper { Value = "BDS (Bachelor of Dental Surgery)", Text = "BDS (Bachelor of Dental Surgery)", IsChecked = false },
                new checkboxlisthelper { Value = "MDS (Master of Dental Surgery)", Text = "MDS (Master of Dental Surgery)", IsChecked = false },
                new checkboxlisthelper { Value = "BAMS (Bachelor of Ayurvedic Medicine and Surgery)", Text = "BAMS (Bachelor of Ayurvedic Medicine and Surgery)", IsChecked = false },
                new checkboxlisthelper { Value = "BHMS (Bachelor of Homeopathic Medicine and Surgery)", Text = "BHMS (Bachelor of Homeopathic Medicine and Surgery)", IsChecked = false },
                new checkboxlisthelper { Value = "DM (Doctorate of Medicine)", Text = "DM (Doctorate of Medicine)", IsChecked = false },
                new checkboxlisthelper { Value = "MCh (Master of Chirurgiae)", Text = "MCh (Master of Chirurgiae)", IsChecked = false },
                new checkboxlisthelper { Value = "BPT (Bachelor of Physiotherapy)", Text = "BPT (Bachelor of Physiotherapy)", IsChecked = false },
                new checkboxlisthelper { Value = "MPT (Master of Physiotherapy)", Text = "MPT (Master of Physiotherapy)", IsChecked = false }
            };
            return qualList;
        }
        public IActionResult Doc_InsertIndex()
        {
            Doctor doc = new Doctor();
            doc.qualList = QualificationData();
            ViewBag.Departments = db.alldepts();
            return View(doc);
        }
        public IActionResult InsertStudent(Doctor objcls, IFormFile singlefile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (singlefile != null && singlefile.Length > 0)
                    {
                        string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Photos");
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + singlefile.FileName;
                        string filePath = Path.Combine(uploadFolder, uniqueFileName);
                        using (var stream = System.IO.File.Create(filePath))
                        {
                            singlefile.CopyTo(stream);
                        }
                        objcls.Doc_photo = "/Photos/" + uniqueFileName;
                    }
                    
                    //for qualification
                    objcls.qualList = QualificationData();
                    var quid = string.Join(",", objcls.selectedqual ?? Array.Empty<string>());
                    objcls.Doc_Qualification = quid;
                    //insert
                    int reg_id = 0;
                    int max_reg_id = db.getmaxregid();
                    if (max_reg_id == 0)
                    {
                        reg_id = 1;
                    }
                    else
                    {
                        reg_id=max_reg_id+1;
                    }
                    objcls.Doc_Id = reg_id;
                    objcls.Doc_status = "Active";
                    string docResult = db.insertDoctor(objcls);

                    if (docResult == "Record inserted successfully")
                    {
                        // Insert Login
                        string loginResult = db.insertLogin(reg_id,objcls.una,objcls.pw,"Doctor");
                        TempData["Message"] = loginResult;
                    }
                    else
                    {
                        TempData["Message"] = docResult;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
            }
            return RedirectToAction("Doc_InsertIndex");
        }
    }
}
