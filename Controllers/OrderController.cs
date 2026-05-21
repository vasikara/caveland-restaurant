using CavelandRestaurant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CavelandRestaurant.Controllers
{
    public class OrderController : Controller
    {
        private readonly IConfiguration _configuration;

        public OrderController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        string GetConnection()
        {
            return _configuration.GetConnectionString("DefaultConnection");
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            List<Order> list = new List<Order>();

            using (SqlConnection con = new SqlConnection(GetConnection()))
            {
                SqlCommand cmd = new SqlCommand("sp_order_getall", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Order
                    {
                        OrderId = Convert.ToInt32(dr["OrderId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"]),
                        TotalAmount = Convert.ToDecimal(dr["TotalAmount"]),
                        PaymentStatus = dr["PaymentStatus"].ToString(),
                        OrderStatus = dr["OrderStatus"].ToString()
                    });
                }
            }
            return View(list);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Order model)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection()))
                {
                    SqlCommand cmd = new SqlCommand("sp_order_insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    cmd.Parameters.AddWithValue("@OrderDate", model.OrderDate);
                    cmd.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);
                    cmd.Parameters.AddWithValue("@OrderStatus", model.OrderStatus);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return RedirectToAction("Create", "Billing");
            }
            catch
            {
                ViewBag.Error = "Order creation failed";
                return View(model);
            }
        }

        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            Order model = new Order();

            using (SqlConnection con = new SqlConnection(GetConnection()))
            {
                SqlCommand cmd = new SqlCommand("sp_order_getbyid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderId", id);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    model.OrderId = Convert.ToInt32(dr["OrderId"]);
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.Phone = dr["Phone"].ToString();
                    model.TotalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                    model.PaymentStatus = dr["PaymentStatus"].ToString();
                    model.OrderStatus = dr["OrderStatus"].ToString();
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Order model)
        {

            if (model == null)
            {
                return Content("Model is NULL - form data not posting");
            }

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection()))
                {
                    SqlCommand cmd = new SqlCommand("sp_order_update", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OrderId", model.OrderId);
                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    cmd.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);
                    cmd.Parameters.AddWithValue("@OrderStatus", model.OrderStatus);

                    con.Open();
                    cmd.ExecuteNonQuery();
 
                }
                return RedirectToAction("Index");
            }
            catch
            {
                ViewBag.Error = "Update failed";
                return View(model);
            }
        }

        // ================= DETAILS =================
        public IActionResult Details(int id)
        {
            Order model = new Order();

            using (SqlConnection con = new SqlConnection(GetConnection()))
            {
                SqlCommand cmd = new SqlCommand("sp_order_getbyid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderId", id);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    model.OrderId = Convert.ToInt32(dr["OrderId"]);
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.Phone = dr["Phone"].ToString();
                    model.OrderDate = Convert.ToDateTime(dr["OrderDate"]);
                    model.TotalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                    model.PaymentStatus = dr["PaymentStatus"].ToString();
                    model.OrderStatus = dr["OrderStatus"].ToString();
                }
            }
            return View(model);
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            return Details(id);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int OrderId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection()))
            {
                SqlCommand cmd = new SqlCommand("sp_order_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderId", OrderId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}
