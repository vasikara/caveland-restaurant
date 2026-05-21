using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CavelandRestaurant.Models;

namespace CavelandRestaurant.Controllers
{
    public class PaymentController : Controller
    {
        private readonly string _connectionString;

        public PaymentController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            List<Payment> list = new List<Payment>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Payment
                    {
                        PaymentId = Convert.ToInt32(dr["PaymentId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        PaymentMethod = dr["PaymentMethod"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"]),
                        TransactionNumber = dr["TransactionNumber"].ToString(),
                        Remarks = dr["Remarks"].ToString(),
                        PaymentDate = Convert.ToDateTime(dr["PaymentDate"])
                    });
                }
            }

            return View(list);
        }

        // ================= CREATE GET =================
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        public IActionResult Create(Payment payment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CustomerName", payment.CustomerName);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@TransactionNumber", payment.TransactionNumber ?? "");
                cmd.Parameters.AddWithValue("@Remarks", payment.Remarks ?? "");

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // ================= DETAILS =================
        public IActionResult Details(int id)
        {
            Payment payment = new Payment();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PaymentId", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader(); if (dr.Read())
                {
                    payment.PaymentId = Convert.ToInt32(dr["PaymentId"]);
                    payment.CustomerName = dr["CustomerName"].ToString();
                    payment.PaymentMethod = dr["PaymentMethod"].ToString();
                    payment.Amount = Convert.ToDecimal(dr["Amount"]);
                    payment.TransactionNumber = dr["TransactionNumber"].ToString();
                    payment.Remarks = dr["Remarks"].ToString();
                    payment.PaymentDate = Convert.ToDateTime(dr["PaymentDate"]);
                }
            }

            return View(payment);
        }

        // ================= EDIT GET =================
        public IActionResult Edit(int id)
        {
            Payment payment = new Payment();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PaymentId", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    payment.PaymentId = Convert.ToInt32(dr["PaymentId"]);
                    payment.CustomerName = dr["CustomerName"].ToString();
                    payment.PaymentMethod = dr["PaymentMethod"].ToString();
                    payment.Amount = Convert.ToDecimal(dr["Amount"]); payment.TransactionNumber = dr["TransactionNumber"].ToString();
                    payment.Remarks = dr["Remarks"].ToString();
                }
            }

            return View(payment);
        }

        // ================= EDIT POST =================
        [HttpPost]
        public IActionResult Edit(Payment payment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_Update", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PaymentId", payment.PaymentId);
                cmd.Parameters.AddWithValue("@CustomerName", payment.CustomerName);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod); cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@TransactionNumber", payment.TransactionNumber ?? "");
                cmd.Parameters.AddWithValue("@Remarks", payment.Remarks ?? "");

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // ================= DELETE GET =================
        public IActionResult Delete(int id)
        {
            Payment payment = new Payment();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_GetById", con); cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PaymentId", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    payment.PaymentId = Convert.ToInt32(dr["PaymentId"]);
                    payment.CustomerName = dr["CustomerName"].ToString();
                    payment.PaymentMethod = dr["PaymentMethod"].ToString();
                    payment.Amount = Convert.ToDecimal(dr["Amount"]);
                }
            }
            return View(payment);
        }

        // ================= DELETE POST =================
        [HttpPost]
        public IActionResult DeleteConfirmed(int PaymentId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Payment_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PaymentId", PaymentId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}
