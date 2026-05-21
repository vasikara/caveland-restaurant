using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using CavelandRestaurant.Models;

namespace CavelandRestaurant.Controllers
{
    public class BillingController : Controller
    {
        private readonly string _connectionString;

        public BillingController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ================== INDEX ==================
        public IActionResult Index()
        {
            List<Billing> list = new List<Billing>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Billing_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Billing
                    {
                        BillId = Convert.ToInt32(dr["BillId"]),
                        OrderId = Convert.ToInt32(dr["OrderId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        TotalAmount = Convert.ToDecimal(dr["TotalAmount"]),
                        Tax = Convert.ToDecimal(dr["Tax"]),
                        GrandTotal = Convert.ToDecimal(dr["GrandTotal"]),
                        PaymentMode = dr["PaymentMode"].ToString(),
                        PaymentStatus = dr["PaymentStatus"].ToString()
                    });
                }
            }
            return View(list);
        }

        // ================== CREATE ==================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Billing model)
        {
            try
            {
                model.GrandTotal = model.TotalAmount + model.Tax;

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Billing_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OrderId", model.OrderId);
                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                    cmd.Parameters.AddWithValue("@Tax", model.Tax);
                    cmd.Parameters.AddWithValue("@GrandTotal", model.GrandTotal);
                    cmd.Parameters.AddWithValue("@PaymentMode", model.PaymentMode);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Error = "Billing creation failed";
                return View(model);
            }
        }

        // ================== DETAILS ==================
        public IActionResult Details(int id)
        {
            Billing model = new Billing();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Billing_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BillId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    model.BillId = Convert.ToInt32(dr["BillId"]);
                    model.OrderId = Convert.ToInt32(dr["OrderId"]);
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.TotalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                    model.Tax = Convert.ToDecimal(dr["Tax"]);
                    model.GrandTotal = Convert.ToDecimal(dr["GrandTotal"]);
                    model.PaymentMode = dr["PaymentMode"].ToString();
                    model.PaymentStatus = dr["PaymentStatus"].ToString();
                }
            }
            return View(model);
        }

        // ================== EDIT ==================
        public IActionResult Edit(int id)
        {
            return Details(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Billing model)
        {
            try
            {
                model.GrandTotal = model.TotalAmount + model.Tax;

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Billing_Update", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BillId", model.BillId);
                    cmd.Parameters.AddWithValue("@OrderId", model.OrderId);
                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                    cmd.Parameters.AddWithValue("@Tax", model.Tax);
                    cmd.Parameters.AddWithValue("@GrandTotal", model.GrandTotal);
                    cmd.Parameters.AddWithValue("@PaymentMode", model.PaymentMode);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Error = "Update failed";
                return View(model);
            }
        }

        // ================== DELETE ==================
        public IActionResult Delete(int id)
        {
            return Details(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int BillId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Billing_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BillId", BillId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
