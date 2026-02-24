using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Finalproject.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection
              ("Data Source=LAPTOP-P06V49DQ\\SQLEXPRESS;Initial Catalog=LMS;" +
              "Integrated Security=True;");
        // GET: Home
        public ActionResult Index()
        {
            //select batch and select category
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1=dt;
            return View();
         
        }
        public ActionResult saveuser(string txt_name,string txt_email,long txt_mobno,HttpPostedFileBase file_profile,
            string ddl_course,string ddl_year,int ddl_batch,string txt_password) {

            string query = $"insert into tbl_student values('{txt_name}',{txt_mobno},'{txt_email}','{txt_password}','{ddl_course}','{ddl_course}','{ddl_year}','{file_profile.FileName}','{ddl_batch}',0,'{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(query,con); 
            con.Open();
            int result=cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                file_profile.SaveAs(Server.MapPath("/Content/profilepic/" + file_profile.FileName));
                return Content("<script>alert('You have registerd successfully " +
                    ".You will receive confirmation from admin very soon via email');" +
                    "location.href='/home/Index'</script>");

            }
            else

            {
                return Content("<script>alert('Try again');location.href='/home/Index'</script>");


            }

        }
        [HttpPost]
        public ActionResult login( string email,string password)
        {
            string query = $"select * from tbl_student where emailid='{email}' and password='{password}'";
            SqlDataAdapter sda=new SqlDataAdapter(query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt32(dt.Rows[0]["status"]) == 1)
                {
                    Session["name"] = dt.Rows[0]["name"];
                    Session["email"]=dt.Rows[0]["emailid"];
                    Session["batch"] = dt.Rows[0]["batch"];
                    Session["picture"]= dt.Rows[0]["picture"];
                    return Content("<script>alert('Welcome');location.href='/student/Dashboard'</script>");
                }
                else
                {
                    return Content("<script>alert('you are not authorise by admin');location.href='/home/Index'</script>");
                }
            }
            else
            {

                return Content("<script>alert('Invailed Id or Password');location.href='/home/Index'</script>");
            }

        }
        [HttpGet]
        public ActionResult Adminlogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult adminsignin(string email,string password)
        {
            if(email.Equals("shivram@g") && password.Equals("123"))
            {
                Session["admin"] = email;

                return Content("<script>alert('welcome');location.href='/Admin/addbatch" +
                    "'</script>");
            }
            else
            {
                return Content("<script>alert('Invailed Id or Password');location.href='/Home/Adminlogin'</script>");
            }
        }
        public ActionResult savemsg(string name, string Email, long phone, string subject,
        string msg, string date)
        {
            string query = $"insert into tbl_contact values('{name}',{phone},'{Email}','{subject}','{msg}','{date}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                return Content("<script>alert('Congatulatiotions data is sent to admin.You will receive ryply sortly.');location.href='/home/index'</script>");

            }
            else

            {
                return Content("<script>alert('Oops Your data is not send? Try again!');location.href='/home/contact'</script>");


            }
        }

    }
}