using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Mvc;

namespace Finalproject.Controllers
{
    public class studentController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString
        );

        // ================= INDEX =================
        public ActionResult Index()
        {
            return View();
        }

        // ================= DASHBOARD =================
        public ActionResult Dashboard()
        {
            if (Session["email"] == null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // ================= COURSES =================
        public ActionResult Courses()
        {
            string query = "select * from tbl_category order by sr desc";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.cat = dt;
            return View();
        }

        public ActionResult Softwarelit()
        {
            return View();
        }

        // ================= TASK =================
        public ActionResult Task()
        {
            if (Session["batch"] == null)
                return RedirectToAction("Index", "Home");

            int batchid = Convert.ToInt32(Session["batch"]);

            string query = @"
                select * 
                from tbl_assignment a
                left join tbl_submittedtask s 
                on a.sr = s.taskno
                where a.batch = @batch
                order by a.sr desc";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@batch", batchid);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.task = dt;
            return View();
        }

        public ActionResult Assignment()
        {
            return View();
        }

        // ================= VIDEO LECTURE =================
        public ActionResult VideoLecture(int? catid)
        {
            if (Session["batch"] == null)
                return RedirectToAction("Index", "Home");

            if (!catid.HasValue)
            {
                return Content("<script>alert('Select category');location.href='/student/Courses'</script>");
            }

            int batchid = Convert.ToInt32(Session["batch"]);

            string query = @"
                select * 
                from tbl_video 
                where batch = @batch and category = @catid
                order by sr";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@batch", batchid);
            cmd.Parameters.AddWithValue("@catid", catid.Value);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.video = dt;
            return View();
        }

        public ActionResult password()
        {
            return View();
        }

        public ActionResult notes()
        {
            return View();
        }

        // ================= LOGOUT =================
        public ActionResult logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ================= SUBMIT TASK =================
        [HttpPost]
        public ActionResult submittedtask(int? taskno, string email, HttpPostedFileBase taskfile)
        {
            try
            {
                if (taskno == null || string.IsNullOrEmpty(email) || taskfile == null)
                {
                    return Content("<script>alert('Fill all fields');location.href='/student/Task'</script>");
                }

                string fileName = System.IO.Path.GetFileName(taskfile.FileName);

                string query = @"
                    insert into tbl_submittedtask
                    (taskno, email, file, date, status, remark)
                    values (@taskno,@email,@file,@date,0,'')";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@taskno", taskno);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@file", fileName);
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));

                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();

                if (result > 0)
                {
                    taskfile.SaveAs(Server.MapPath("/Content/answer/" + fileName));

                    return Content("<script>alert('Task submitted successfully');location.href='/student/Task'</script>");
                }
                else
                {
                    return Content("<script>alert('Not submitted');location.href='/student/Task'</script>");
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/student/Task'</script>");
            }
        }

        // ================= CHANGE PASSWORD =================
        [HttpPost]
        public ActionResult changepass(string opasswd, string npasswd, string cpasswd)
        {
            try
            {
                if (Session["email"] == null)
                    return RedirectToAction("Index", "Home");

                if (npasswd != cpasswd)
                {
                    return Content("<script>alert('Passwords do not match');location.href='/student/password'</script>");
                }

                string email = Session["email"].ToString();

                string query = @"
                    update tbl_student 
                    set password=@newpass 
                    where emailid=@email and password=@oldpass";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@newpass", npasswd);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@oldpass", opasswd);

                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();

                if (result > 0)
                {
                    Session.Clear();
                    return Content("<script>alert('Password updated');location.href='/home/Index'</script>");
                }
                else
                {
                    return Content("<script>alert('Old password incorrect');location.href='/student/password'</script>");
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/student/password'</script>");
            }
        }
    }
}