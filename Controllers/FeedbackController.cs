using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using CavelandRestaurant.Models;
using Microsoft.Extensions.Configuration;

namespace CavelandRestaurant.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly IConfiguration _configuration;

        public FeedbackController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // ============================
        // INDEX – GET ALL FEEDBACK
        // ============================
        public IActionResult Index()
        {
            List<Feedback> list = new List<Feedback>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Feedback_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Feedback
                    {
                        FeedbackId = Convert.ToInt32(dr["FeedbackId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        Email = dr["Email"].ToString(),
                        Rating = Convert.ToInt32(dr["Rating"]),
                        Comments = dr["Comments"].ToString(),
                        Status = dr["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                    });
                }
            }
            return View(list);
        }

        // ============================
        // CREATE – GET
        // ============================
        public IActionResult Create()
        {
            return View();
        }

        // ============================
        // CREATE – POST
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Feedback model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (SqlConnection con = GetConnection())
                    {
                        SqlCommand cmd = new SqlCommand("sp_Feedback_Insert", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@Rating", model.Rating);
                        cmd.Parameters.AddWithValue("@Comments", model.Comments);
                        cmd.Parameters.AddWithValue("@Status", "Pending");

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    TempData["success"] = "Feedback submitted successfully";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(model);
        }

        // ============================
        // DETAILS
        // ============================
        public IActionResult Details(int id)
        {
            Feedback model = new Feedback();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Feedback_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FeedbackId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    model.FeedbackId = Convert.ToInt32(dr["FeedbackId"]);
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.Email = dr["Email"].ToString();
                    model.Rating = Convert.ToInt32(dr["Rating"]);
                    model.Comments = dr["Comments"].ToString();
                    model.Status = dr["Status"].ToString();
                    model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                }
            }
            return View(model);
        }

        // ============================
        // EDIT – GET
        // ============================
        public IActionResult Edit(int id)
        {
            Feedback model = new Feedback();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Feedback_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FeedbackId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    model.FeedbackId = Convert.ToInt32(dr["FeedbackId"]);
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.Email = dr["Email"].ToString();
                    model.Rating = Convert.ToInt32(dr["Rating"]);
                    model.Comments = dr["Comments"].ToString();
                    model.Status = dr["Status"].ToString();
                }
            }
            return View(model);
        }

        // ============================
        // EDIT – POST
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Feedback model)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_Feedback_Update", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FeedbackId", model.FeedbackId);
                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Rating", model.Rating);
                    cmd.Parameters.AddWithValue("@Comments", model.Comments);
                    cmd.Parameters.AddWithValue("@Status", model.Status);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["success"] = "Feedback updated successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }

        // ============================
        // DELETE – GET
        // ============================
        public IActionResult Delete(int id)
        {
            return Details(id);
        }

        // ============================
        // DELETE – POST
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int feedbackId)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Feedback_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FeedbackId", feedbackId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["success"] = "Feedback deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
