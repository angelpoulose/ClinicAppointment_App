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
            SqlCommand cmd1 = new SqlCommand("sp_getusertype", con);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@reg_id", reg_id);
            con.Open();
            string? log_type=cmd1.ExecuteScalar().ToString();
            con.Close();
            return log_type;
        }
        }
    }

