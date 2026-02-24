using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Finalproject.Controllers
{
    public class studentController : Controller
    {
        
        SqlConnection con = new SqlConnection
              ("Data Source=LAPTOP-P06V49DQ\\SQLEXPRESS;Initial Catalog=LMS;" +
              "Integrated Security=True;")
              ;
        // GET: student
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Dashboard()
        { 
        
            return View();
        }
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

        public ActionResult Task()
        {//
            int batchid = Convert.ToInt32(Session["batch"]);
            string query =  $"select * from tbl_assignment  left join tbl_submittedtask on tbl_assignment.sr=taskno  order by tbl_assignment.sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query,con);
            DataTable dt= new DataTable();
            sda.Fill(dt);
            ViewBag.task = dt;


            return View();
        }
        public ActionResult Assignment()
        {

            return View();
        }
        public ActionResult VideoLecture(int? catid)
        {
            if(catid.HasValue)
            {
                int batchid = Convert.ToInt32(Session["batch"]);

                string query = $"select * from tbl_video where batch={batchid} and category={catid} order by sr";
                SqlDataAdapter sda = new SqlDataAdapter(query,con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                ViewBag.video = dt;
                return View();
            }
            else
            {
                return Content("<script>alert('Please select a video category');location.href='/student/Courses'</script>");
            }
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
     
            public ActionResult logout()
        {
            Session.RemoveAll();
          return   Content("<script>location.href='/home/Index'</script>");
        }
        [HttpPost]
        public ActionResult submittedtask(int? taskno,string email,HttpPostedFileBase taskfile)
        {
            // return Content(taskno+email+taskfile);
                string query = $"insert into tbl_submittedtask Values({taskno},'{email}','{taskfile.FileName}','{DateTime.Now.ToString("yyyy-MM-dd")}',0,'')";
            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                taskfile.SaveAs(Server.MapPath("/Content/answer/" + taskfile.FileName));
                return Content("<script>alert('Your file is submitted successfuly.');location.href='/student/Task'</script>");

            }
            else

            {
                return Content("<script>alert('File not submitted');location.href='/student/Task'</script>");


            }

        }
        [HttpPost]
        public ActionResult changepass(string opasswd, string npasswd, string cpasswd)
        {
            if (npasswd.Equals(cpasswd))
            {
                string email = Session["email"].ToString();
                string query = $"update tbl_student set password='{npasswd}' where emailid='{email}' and password='{opasswd}'";
                SqlCommand cmd=new SqlCommand(query, con);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();
                if(result > 0)
                
                    {
                    Session.RemoveAll();
                    return Content("<script>alert('Password updated');location.href='/home/Index'</script>");
                }
                else
                {
                    return Content("<script>alert('Not changed old password not matched');location.href='/student/password'</script>");
                }

            }
            else {
                return Content("<script>alert('new password and confirm password should match');location.href='/student/password'</script>");

            } 
        }
    }
}