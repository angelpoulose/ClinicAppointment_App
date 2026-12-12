using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace ClinicAppointment_App.Models
{
    public class ClinicDB
    {
        SqlConnection con;
        public ClinicDB()
        {
            con = new SqlConnection("server=DESKTOP-7VCI1GB\\SQLEXPRESS;database=ClinicDB;integrated security=true");
        }
        public string insertDoctor(Doctor doc)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_docinsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Doc_Id", doc.Doc_Id);
                cmd.Parameters.AddWithValue("@Dept_Id", doc.Dept_Id);
                cmd.Parameters.AddWithValue("@Doc_FullName", doc.Doc_FullName);
                cmd.Parameters.AddWithValue("@Doc_age", doc.Doc_age);
                cmd.Parameters.AddWithValue("@Doc_Phone", doc.Doc_Phone);
                cmd.Parameters.AddWithValue("@Doc_photo", doc.Doc_photo);
                cmd.Parameters.AddWithValue("@Doc_email", doc.Doc_email);
                cmd.Parameters.AddWithValue("@Doc_Qualification", doc.Doc_Qualification);
                cmd.Parameters.AddWithValue("@Doc_Address", doc.Doc_Address);
                cmd.Parameters.AddWithValue("@Doc_Gender", doc.Doc_Gender);
                cmd.Parameters.AddWithValue("@ExperienceYears", doc.ExperienceYears);
                cmd.Parameters.AddWithValue("@Doc_status", doc.Doc_status);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i == 1)
                    return "Record inserted successfully";
                else
                    return "Record not inserted";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                return ex.Message.ToString();
            }
        }
        public string insertPatient(Patient patient)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_patientinsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Patient_Id", patient.Patient_Id);
                cmd.Parameters.AddWithValue("@Patient_FullName", patient.Patient_FullName);
                cmd.Parameters.AddWithValue("@Patient_age", patient.Patient_age);
                cmd.Parameters.AddWithValue("@Patient_Email", patient.Patient_Email);
                cmd.Parameters.AddWithValue("@Patient_Phone", patient.Patient_Phone);
                cmd.Parameters.AddWithValue("@Patient_DOB", patient.Patient_DOB);
                cmd.Parameters.AddWithValue("@Patient_Gender", patient.Patient_Gender);
                cmd.Parameters.AddWithValue("@Patient_Address", patient.Patient_Address);
                cmd.Parameters.AddWithValue("@Patient_status", patient.Patient_status);
                
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i == 1)
                    return "Record inserted successfully";
                else
                    return "Record not inserted";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                return ex.Message.ToString();
            }
        
        }
        public List<SelectListItem> alldepts()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            List<SelectListItem> departments = new List<SelectListItem>();
            SqlCommand cmd = new SqlCommand("sp_selectAllDepts", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                departments.Add(new SelectListItem
                {
                    Value = dr["Dept_Id"].ToString(),
                    Text = dr["Dept_Name"].ToString()
                });
            }
            con.Close();
            return departments;
        }
        public int getmaxregid()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            SqlCommand cmd = new SqlCommand("sp_selectmaxreg_id", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            try
            {
                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value || result == null)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
            finally
            {
                con.Close();
            }
        }
        public string insertLogin(int reg_id, string? una, string? pw, string log_type)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_loginInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@reg_id", reg_id);
                cmd.Parameters.AddWithValue("@una", una);
                cmd.Parameters.AddWithValue("@pw", pw);
                cmd.Parameters.AddWithValue("@log_type", log_type);

                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();

                if (i == 1)
                    return "Regsitered successfully";
                else
                    return "Login record not inserted";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                return ex.Message;
            }
        }
        public string login(loginCls login)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            SqlCommand cmd1 = new SqlCommand("sp_Countreg_id", con);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@una", login.una);
            cmd1.Parameters.AddWithValue("@pw", login.pw);
            con.Open();
            int countreg_id = Convert.ToInt32(cmd1.ExecuteScalar());
            con.Close();
            if (countreg_id == 1)
            {
                SqlCommand cmd2 = new SqlCommand("sp_getreg_id", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@una", login.una);
                cmd2.Parameters.AddWithValue("@pw", login.pw);
                con.Open();
                string? reg_id = cmd2.ExecuteScalar().ToString();
                con.Close();
                return reg_id; 
            }
            else
            {
                return "invalid login credentials";
            }
        }
        public string Getlog_type(int reg_id)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            SqlCommand cmd1 = new SqlCommand("sp_getusertype", con);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@reg_id", reg_id);
            con.Open();
            string? log_type=cmd1.ExecuteScalar().ToString();
            con.Close();
            return log_type;
        }
        public List<DoctorSchedule> getSchedules(int? docId)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            List<DoctorSchedule> list = new List<DoctorSchedule>();
            
                SqlCommand cmd = new SqlCommand(
                    "SELECT Schedule_Id, Doc_Id, DayOfWeek, StartTime, EndTime, SlotMinutes " +
                    "FROM dbo.DoctorSchedules WHERE Doc_Id = @Doc_Id ORDER BY DayOfWeek, StartTime", con);
                cmd.Parameters.AddWithValue("@Doc_Id", docId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new DoctorSchedule
                    {
                        Schedule_Id = Convert.ToInt32(dr["Schedule_Id"]),
                        Doc_Id = Convert.ToInt32(dr["Doc_Id"]),
                        DayOfWeek = Convert.ToInt32(dr["DayOfWeek"]),
                        StartTime = (TimeSpan)dr["StartTime"],
                        EndTime = (TimeSpan)dr["EndTime"],
                        SlotMinutes = Convert.ToInt32(dr["SlotMinutes"])
                    });
                }
            con.Close();
            return list;
        }
        public List<TimeOff> getTimeOffs(int? docId)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            List<TimeOff> list = new List<TimeOff>();
            
                SqlCommand cmd = new SqlCommand(
                    "SELECT TimeOff_Id, Doc_Id, StartDate, EndDate, Reason FROM dbo.TimeOffs " +
                    "WHERE Doc_Id = @Doc_Id ORDER BY StartDate", con);
                cmd.Parameters.AddWithValue("@Doc_Id", docId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new TimeOff
                    {
                        TimeOff_Id = Convert.ToInt32(dr["TimeOff_Id"]),
                        Doc_Id = Convert.ToInt32(dr["Doc_Id"]),
                        StartDate = Convert.ToDateTime(dr["StartDate"]),
                        EndDate = Convert.ToDateTime(dr["EndDate"]),
                        Reason = dr["Reason"] == DBNull.Value ? null : dr["Reason"].ToString()
                    });
                }
            con.Close();
            return list;
        }
        public string deleteSchedule(int scheduleId, int docId)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.DoctorSchedules WHERE Schedule_Id = @id AND Doc_Id = @Doc_Id", con);
                    cmd.Parameters.AddWithValue("@id", scheduleId);
                    cmd.Parameters.AddWithValue("@Doc_Id", docId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                con.Close();
                return "Working hours removed";
            }
            catch (Exception ex) { return ex.Message; }
        }
        public string deleteTimeOff(int timeOffId, int docId)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.TimeOffs WHERE TimeOff_Id = @id AND Doc_Id = @Doc_Id", con);
                    cmd.Parameters.AddWithValue("@id", timeOffId);
                    cmd.Parameters.AddWithValue("@Doc_Id", docId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                con.Close();
                return "Time off removed";
            }
            catch (Exception ex) { return ex.Message; }
        }
        public string insertTimeOff(TimeOff t)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.TimeOffs (Doc_Id, StartDate, EndDate, Reason) " +
                        "VALUES (@Doc_Id, @StartDate, @EndDate, @Reason)", con);
                    cmd.Parameters.AddWithValue("@Doc_Id", t.Doc_Id);
                    cmd.Parameters.AddWithValue("@StartDate", t.StartDate.Date);
                    cmd.Parameters.AddWithValue("@EndDate", t.EndDate.Date);
                    cmd.Parameters.AddWithValue("@Reason", (object?)t.Reason ?? DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                con.Close();
                return "Time off added";
            }
            catch (Exception ex) { return ex.Message; }
        }
        public string insertSchedule(DoctorSchedule s)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.DoctorSchedules (Doc_Id, DayOfWeek, StartTime, EndTime, SlotMinutes) " +
                        "VALUES (@Doc_Id, @DayOfWeek, @StartTime, @EndTime, @SlotMinutes)", con);
                    cmd.Parameters.AddWithValue("@Doc_Id", s.Doc_Id);
                    cmd.Parameters.AddWithValue("@DayOfWeek", s.DayOfWeek);
                    cmd.Parameters.AddWithValue("@StartTime", s.StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", s.EndTime);
                    cmd.Parameters.AddWithValue("@SlotMinutes", s.SlotMinutes);
                    con.Open();
                    cmd.ExecuteNonQuery();
                con.Close();
                return "Working hours added";
            }
            catch (Exception ex) { return ex.Message; }
        }
        public List<Appointment> getDoctorAppointments(int docId, DateTime day)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            List<Appointment> list = new List<Appointment>();
            
                SqlCommand cmd = new SqlCommand(
                    "SELECT a.Appt_Id, a.Doc_Id, a.Patient_Id, a.StartTime, a.EndTime, a.Status, a.Reason, " +
                    "p.Patient_FullName, p.Patient_Phone " +
                    "FROM dbo.Appointments a INNER JOIN dbo.Patients p ON a.Patient_Id = p.Patient_Id " +
                    "WHERE a.Doc_Id = @Doc_Id AND a.StartTime >= @From AND a.StartTime < @To AND a.Status <> 4 " +
                    "ORDER BY a.StartTime", con);
                cmd.Parameters.AddWithValue("@Doc_Id", docId);
                cmd.Parameters.AddWithValue("@From", day.Date);
                cmd.Parameters.AddWithValue("@To", day.Date.AddDays(1));
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Appointment
                    {
                        Appt_Id = Convert.ToInt32(dr["Appt_Id"]),
                        Doc_Id = Convert.ToInt32(dr["Doc_Id"]),
                        Patient_Id = Convert.ToInt32(dr["Patient_Id"]),
                        StartTime = Convert.ToDateTime(dr["StartTime"]),
                        EndTime = Convert.ToDateTime(dr["EndTime"]),
                        Status = Convert.ToInt32(dr["Status"]),
                        Reason = dr["Reason"] == DBNull.Value ? null : dr["Reason"].ToString(),
                        Patient_FullName = dr["Patient_FullName"].ToString(),
                        Patient_Phone = dr["Patient_Phone"] == DBNull.Value ? null : dr["Patient_Phone"].ToString()
                    });
                }
            con.Close();
            return list;
        }
        public TimeOff? getTimeOffOnDate(int docId, DateTime day)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 TimeOff_Id, Doc_Id, StartDate, EndDate, Reason FROM dbo.TimeOffs " +
                    "WHERE Doc_Id = @Doc_Id AND StartDate <= @Day AND EndDate >= @Day", con);
                cmd.Parameters.AddWithValue("@Doc_Id", docId);
                cmd.Parameters.AddWithValue("@Day", day.Date);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new TimeOff
                    {
                        TimeOff_Id = Convert.ToInt32(dr["TimeOff_Id"]),
                        Doc_Id = Convert.ToInt32(dr["Doc_Id"]),
                        StartDate = Convert.ToDateTime(dr["StartDate"]),
                        EndDate = Convert.ToDateTime(dr["EndDate"]),
                        Reason = dr["Reason"] == DBNull.Value ? null : dr["Reason"].ToString()
                    };
                }
            con.Close();
            
            return null;
        }
        public string completeAppointment(int apptId, int docId)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                int rows;
                
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.Appointments SET Status = 2 " +
                        "WHERE Appt_Id = @id AND Doc_Id = @Doc_Id AND Status = 1", con);
                    cmd.Parameters.AddWithValue("@id", apptId);
                    cmd.Parameters.AddWithValue("@Doc_Id", docId);
                    con.Open();
                    rows = cmd.ExecuteNonQuery();
                con.Close();
                return rows > 0 ? "Appointment marked as completed"
                                : "Only checked-in appointments can be marked as completed";
            }
            catch (Exception ex) { return ex.Message; }
        }

    }
}

