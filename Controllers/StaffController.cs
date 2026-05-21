using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CavelandRestaurant.Models;

namespace CavelandRestaurant.Controllers
{
    public class StaffController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public StaffController(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        // ===================== INDEX =====================
        public IActionResult Index()
        {
            List<Staff> staffList = new List<Staff>();

            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_staff_getall", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    staffList.Add(new Staff
                    {
                        StaffId = Convert.ToInt32(dr["StaffId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Role = dr["Role"].ToString(),
                        Salary = Convert.ToDecimal(dr["Salary"]),
                        JoiningDate = Convert.ToDateTime(dr["JoiningDate"]),
                        Status = dr["Status"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(staffList);
        }

        // ===================== CREATE =====================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Staff staff)
        {
            if (!ModelState.IsValid)
                return View(staff);

            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_staff_insert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", staff.FullName);
                cmd.Parameters.AddWithValue("@Email", staff.Email);
                cmd.Parameters.AddWithValue("@Phone", staff.Phone);
                cmd.Parameters.AddWithValue("@Role", staff.Role);
                cmd.Parameters.AddWithValue("@Salary", staff.Salary);
                cmd.Parameters.AddWithValue("@JoiningDate", staff.JoiningDate);
                cmd.Parameters.AddWithValue("@Status", staff.Status);

                con.Open();
                cmd.ExecuteNonQuery();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Error = "Staff creation failed";
                return View(staff);
            }
        }

        // ===================== DETAILS =====================
        public IActionResult Details(int id)
        {
            Staff staff = new Staff();

            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_staff_getbyid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    staff.StaffId = Convert.ToInt32(dr["StaffId"]);
                    staff.FullName = dr["FullName"].ToString();
                    staff.Email = dr["Email"].ToString();
                    staff.Phone = dr["Phone"].ToString();
                    staff.Role = dr["Role"].ToString();
                    staff.Salary = Convert.ToDecimal(dr["Salary"]);
                    staff.JoiningDate = Convert.ToDateTime(dr["JoiningDate"]);
                    staff.Status = dr["Status"].ToString();
                }
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }

            return View(staff);
        }

        // ===================== EDIT =====================
        public IActionResult Edit(int id)
        {
            return Details(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Staff staff)
        {
            if (!ModelState.IsValid)
                return View(staff);

            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_staff_update", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffId", staff.StaffId);
                cmd.Parameters.AddWithValue("@FullName", staff.FullName);
                cmd.Parameters.AddWithValue("@Email", staff.Email);
                cmd.Parameters.AddWithValue("@Phone", staff.Phone);
                cmd.Parameters.AddWithValue("@Role", staff.Role);
                cmd.Parameters.AddWithValue("@Salary", staff.Salary);
                cmd.Parameters.AddWithValue("@JoiningDate", staff.JoiningDate);
                cmd.Parameters.AddWithValue("@Status", staff.Status);

                con.Open();
                cmd.ExecuteNonQuery();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Error = "Update failed";
                return View(staff);
            }
        }

        // ===================== DELETE =====================
        public IActionResult Delete(int id)
        {
            return Details(id);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_staff_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffId", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch
            {
                ViewBag.Error = "Delete failed";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
