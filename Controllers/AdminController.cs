using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Web.WebPages;
using System.Configuration;

namespace Finalproject.Controllers
{
    //hw save contact data in data base
    public class AdminController : Controller
    {
        //SqlConnection con = new SqlConnection
        //       ("Data Source=LAPTOP-P06V49DQ\\SQLEXPRESS;Initial Catalog=LMS;" +
        //       "Integrated Security=True;")
        //       ;
        SqlConnection con = new SqlConnection(
    ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString
);
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AddBatch()
        {
            //select all data from tbl_batch
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);


            //transfer data of ViewBag to viewpage
            ViewBag.data = dt;
            return View();
        }
        public ActionResult AddVideoCategory()
        {
            //select all data from tbl_batch
            string query = "select * from tbl_category order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);


            //transfer data of ViewBag to viewpage
            ViewBag.data = dt;
            return View();
        }
        public ActionResult Add()
        {
            return View();
        }

        public ActionResult videoSubmissionForm()
        {
            //select batch & category
            //Query=a sda=b dt=table1
            string a = "select * from tbl_batch order by sr desc";
            SqlDataAdapter b = new SqlDataAdapter(a, con);
            DataTable table1 = new DataTable();
            b.Fill(table1);

            //select data from video category
            //command =c 
            string c = "select * from tbl_category order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(c, con);
            DataTable table2 = new DataTable();
            adapter.Fill(table2);

            string d = "select * from tbl_video order by sr desc";
            SqlDataAdapter e = new SqlDataAdapter(d, con);
            DataTable table3 = new DataTable();
            e.Fill(table3);

            ViewBag.table1 = table1;
            ViewBag.table2 = table2;
            ViewBag.table3 = table3;
            return View();
        }
        public ActionResult submit()
        {
            return View();
        }
        public ActionResult contact()
        {
            //select all data from tbl_batch
            string query = "select * from tbl_contact order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);


            //transfer data of ViewBag to viewpage
            ViewBag.data = dt;
            return View();
        }
        public ActionResult assignment()
        {
            //select batch & category
            //Query=a sda=b dt=table1
            string query = "select * from tbl_assignment order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            string a = "select * from tbl_batch order by sr desc";
            SqlDataAdapter b = new SqlDataAdapter(a, con);
            DataTable c = new DataTable();
            b.Fill(c);


            ViewBag.table1 = dt;
            ViewBag.table2 = c;
            return View();
        }




        [HttpPost]
        //insert batch into database
        public ActionResult savebatch(string txt_class)
        {



            string query = $"insert into tbl_batch values ('{txt_class}',1)";


            SqlCommand cmd = new SqlCommand(query, con);


            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();


            if (result > 0)
            {
                return Content("<script>alert('Batch Added');location.href='/admin/AddBatch'</script>");

            }
            else

            {
                return Content("<script>alert('Your Batch is not Added');location.href='/admin/AddBatch'</script>");


            }
        }




        //if i have file uploading then method =post & enctype=
        [HttpPost]
        public ActionResult category(string txt_Category, HttpPostedFileBase file_Thumbnail)
        {
            string query = $"insert into tbl_category values('{txt_Category}','{file_Thumbnail.FileName}','{DateTime.Now}')";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                file_Thumbnail.SaveAs(Server.MapPath("/Content/categorypic/" + file_Thumbnail.FileName));
                return Content("<script>alert('Congatulatiotions your video category added');location.href='/admin/AddVideoCategory'</script>");

            }
            else

            {
                return Content("<script>alert('oops your data is not Added');location.href='/admin/AddVideoCategory'</script>");


            }


        }//save video in database
        [HttpPost]
        public ActionResult savevideo(string txt_title, int ddl_batch, int ddl_category,
            string txt_desc, string txt_link, HttpPostedFileBase file_thumbnail)
        {
            string query = $"insert into tbl_video values ('{txt_title}',{ddl_batch},{ddl_category},'{txt_desc}','{txt_link}','{file_thumbnail.FileName}','{DateTime.Now}')";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();


            if (result > 0)
            {
                file_thumbnail.SaveAs(Server.MapPath("/Content/videopic/" + file_thumbnail.FileName));
                return Content("<script>alert('Congatulatiotions Your Video  Added');location.href='/admin/videoSubmissionForm'</script>");

            }
            else

            {
                return Content("<script>alert('Oops Your Video Is Not Added');location.href='/admin/videoSubmissionForm'</script>");


            }


        }//save video in database

        [HttpPost]
        public ActionResult saveassignment(int ddl_batch, string txt_subject, string txt_title, DateTime date_lastdate, HttpPostedFileBase file_assignment, string txt_teacher, string txt_desc)
        {
            string query = $"insert into tbl_assignment values({ddl_batch},'{txt_subject}','{txt_title}','{txt_desc}','{file_assignment.FileName}','{txt_teacher}','{date_lastdate.ToString("yyyy-MM-dd")}','{DateTime.Now.ToString("yyyy-MM-dd")}',1) ";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                file_assignment.SaveAs(Server.MapPath("/Content/assignmentfile/" + file_assignment.FileName));
                return Content("<script>alert('Congatulatiotions Your Assignment  Added');location.href='/admin/assignment'</script>");

            }
            else

            {
                return Content("<script>alert('Oops Your Assignment Is Not Added');location.href='/admin/assignment'</script>");


            }


        }
        public ActionResult manageassignment()
        {
            string query = "select * from tbl_submittedtask left join" +
                " tbl_assignment on taskno=tbl_assignment.sr\r\nleft join" +
                " tbl_student on tbl_submittedtask.userid=tbl_student.emailid order by tbl_submittedtask\r\n.sr desc";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.assignment = dt
                ;

            return View();
        }
        public ActionResult Notes()
        {
            string query = "select * from tbl_batch order by Sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;
            return View();
        }
        [HttpPost]
        public ActionResult savenotes(string txt_title, string txt_desc, string txt_teacher, int ddl_batch, HttpPostedFileBase file_notes)
        {
            string query = $"insert into tbl_notes values ('{txt_title}','{txt_desc}','{txt_teacher}','{file_notes.FileName}',{ddl_batch},'{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                file_notes.SaveAs(Server.MapPath("/content/notes/" + file_notes.FileName));
                return Content("<script>alert('notes Added Succesfully!'); location.href='/admin/notes'</script>");
            }
            else
            {
                return Content("<script>alert('Assignment Not Added!');location.href ='/admin/notes'</script>");
            }
        }

        public ActionResult ManageStudent()
        {
            string query = "select * from tbl_student left join tbl_batch on tbl_student.batch=tbl_batch.sr\r\norder by regdate";


            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ViewBag.data = dt;
            return View();
        }
        public ActionResult updatestatus(string email, int? status)
        {
            if (!email.IsEmpty() && status.HasValue)
            {
                int s = status == 0 ? 1 : 0;
                string query = $"update tbl_student set status={s}where emailid='{email}'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                int r = cmd.ExecuteNonQuery();
                con.Close();
                return Content("<script>alert('status updated');location.href='/admin/Managestudent'</script>");
            }
            else
            {
                return Content("<script>alert('Try agian');location.href='/admin/Managestudent'</script>");
            }
        }
        public ActionResult logout()
        {
            Session.Remove("admin");
            return Content("<script>alert('Logged out');location.href='/home/adminlogin'</script>");
        }
    }
}