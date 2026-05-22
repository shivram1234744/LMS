using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace Finalproject.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString
        );

        // ================= INDEX =================
        public ActionResult Index()
        {
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.table1 = dt;
            return View();
        }

        // ================= REGISTER USER =================
        public ActionResult saveuser(
            string txt_name,
            string txt_email,
            long? txt_mobno,
            HttpPostedFileBase file_profile,
            string ddl_course,
            string ddl_year,
            int? ddl_batch,
            string txt_password)
        {
            try
            {
                // NULL SAFETY CHECK
                if (string.IsNullOrEmpty(txt_name) ||
                    string.IsNullOrEmpty(txt_email) ||
                    txt_mobno == null ||
                    ddl_batch == null ||
                    file_profile == null)
                {
                    return Content("<script>alert('Please fill all fields');location.href='/home/Index'</script>");
                }

                string fileName = System.IO.Path.GetFileName(file_profile.FileName);

                string query = @"INSERT INTO tbl_student 
                (name, mobile, emailid, password, course, course2, year, picture, batch, status, created_date)
                VALUES 
                (@name,@mobile,@email,@password,@course,@course2,@year,@picture,@batch,0,@date)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txt_name);
                cmd.Parameters.AddWithValue("@mobile", txt_mobno);
                cmd.Parameters.AddWithValue("@email", txt_email);
                cmd.Parameters.AddWithValue("@password", txt_password);
                cmd.Parameters.AddWithValue("@course", ddl_course);
                cmd.Parameters.AddWithValue("@course2", ddl_course);
                cmd.Parameters.AddWithValue("@year", ddl_year);
                cmd.Parameters.AddWithValue("@picture", fileName);
                cmd.Parameters.AddWithValue("@batch", ddl_batch);
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));

                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();

                if (result > 0)
                {
                    file_profile.SaveAs(Server.MapPath("/Content/profilepic/" + fileName));

                    //return Content("<script>alert('Registered Successfully');location.href='/home/Index'</script>");
                    return Content("<script>alert('student Added');location.href='/home/index'</script>");
                }
                else
                {
                    return Content("<script>alert('Try Again');location.href='/home/Index'</script>");
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/home/Index'</script>");
            }
        }

        // ================= LOGIN =================
        [HttpPost]
        public ActionResult login(string email, string password)
        {
            try
            {
                string query = "select * from tbl_student where emailid=@email and password=@password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@email", email ?? "");
                cmd.Parameters.AddWithValue("@password", password ?? "");

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["status"]) == 1)
                    {
                        Session["name"] = dt.Rows[0]["name"].ToString();
                        Session["email"] = dt.Rows[0]["emailid"].ToString();
                        Session["batch"] = dt.Rows[0]["batch"].ToString();
                        Session["picture"] = dt.Rows[0]["picture"].ToString();

                        return Content("<script>alert('Welcome');location.href='/student/Dashboard'</script>");
                    }
                    else
                    {
                        return Content("<script>alert('Not authorized by admin');location.href='/home/Index'</script>");
                    }
                }
                else
                {
                    return Content("<script>alert('Invalid ID or Password');location.href='/home/Index'</script>");
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/home/Index'</script>");
            }
        }

        // ================= ADMIN LOGIN =================
        [HttpGet]
        public ActionResult Adminlogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult adminsignin(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return Content("<script>alert('Fill email and password');location.href='/Home/Adminlogin'</script>");
            }

            if (email == "shivram@gmail.com" && password == "123")
            {
                Session["admin"] = email;
                return Content("<script>alert('Welcome Admin');location.href='/Admin/addbatch'</script>");
            }
            else
            {
                return Content("<script>alert('Invalid login');location.href='/Home/Adminlogin'</script>");
            }
        }

        // ================= CONTACT =================
        public ActionResult savemsg(string name, string Email, long? phone, string subject, string msg, string date)
        {
            try
            {
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(Email))
                {
                    return Content("<script>alert('Fill required fields');location.href='/home/contact'</script>");
                }

                string query = @"INSERT INTO tbl_contact 
                (name, phone, email, subject, message, date)
                VALUES (@name,@phone,@Email,@subject,@msg,@date)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@phone", phone ?? 0);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@subject", subject ?? "");
                cmd.Parameters.AddWithValue("@msg", msg ?? "");
                cmd.Parameters.AddWithValue("@date", date ?? DateTime.Now.ToString("yyyy-MM-dd"));

                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();

                if (result > 0)
                {
                    return Content("<script>alert('Message sent successfully');location.href='/home/index'</script>");
                }
                else
                {
                    return Content("<script>alert('Try again');location.href='/home/contact'</script>");
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/home/contact'</script>");
            }
        }
    }
}