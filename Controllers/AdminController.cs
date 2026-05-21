using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CavelandRestaurant.Models;

namespace CavelandRestaurant.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("AdminId") != null;
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Admin admin)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_login", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", admin.Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", admin.PasswordHash);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        HttpContext.Session.SetInt32("AdminId", Convert.ToInt32(dr["AdminId"]));
                        HttpContext.Session.SetString("AdminName", dr["FullName"].ToString());
                        HttpContext.Session.SetString("AdminEmail", dr["Email"].ToString());
                        HttpContext.Session.SetString("Role", dr["Role"].ToString());
                        HttpContext.Session.SetString("Phone", dr["Phone"].ToString());

                        return RedirectToAction("Dashboard");
                    }
                    else
                    {
                        ViewBag.Error = "Invalid Email or Password";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(admin);
        } 

        // =========================
        // REGISTER - GET
        // =========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // =========================
        // REGISTER - POST
        // =========================
        [HttpPost]
        public IActionResult Register(Admin model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                string connStr = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_admin_insert", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FullName", model.FullName);
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@PasswordHash", model.PasswordHash);
                        cmd.Parameters.AddWithValue("@Role", model.Role);
                        cmd.Parameters.AddWithValue("@Phone", model.Phone);

                        //PasswordHash
                        //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
                        //cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "Email already exists!";
                return View(model);
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = "Something went wrong. Please try again.";
                return View(model);
            }
        }

      

// ================= DASHBOARD =================

public IActionResult Dashboard()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            return View();
        }

        // ================= INDEX (GET ALL ADMINS) =================

        public IActionResult Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            List<Admin> list = new List<Admin>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_getall", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        list.Add(new Admin
                        {
                            AdminId = Convert.ToInt32(dr["AdminId"]),
                            FullName = dr["FullName"].ToString(),
                            Email = dr["Email"].ToString(),
                            Role = dr["Role"].ToString(),
                            Phone = dr["Phone"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(list);
        }

        // ================= DETAILS =================

        public IActionResult Details(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            Admin admin = new Admin();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_getbyid", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AdminId", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        admin.AdminId = Convert.ToInt32(dr["AdminId"]);
                        admin.FullName = dr["FullName"].ToString();
                        admin.Email = dr["Email"].ToString();
                        admin.Role = dr["Role"].ToString();
                        admin.Phone = dr["Phone"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(admin);
        }

        // ================= EDIT =================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            Admin admin = new Admin();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_admin_getbyid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AdminId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    admin.AdminId = Convert.ToInt32(dr["AdminId"]);
                    admin.FullName = dr["FullName"].ToString();
                    admin.Email = dr["Email"].ToString();
                    admin.PasswordHash = dr["PasswordHash"].ToString();
                    admin.Role = dr["Role"].ToString();
                    admin.Phone = dr["Phone"].ToString();
                }
            }
            return View(admin);
        }

        [HttpPost]
        public IActionResult Edit(Admin admin)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_update", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AdminId", admin.AdminId);
                    cmd.Parameters.AddWithValue("@FullName", admin.FullName);
                    cmd.Parameters.AddWithValue("@Email", admin.Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", admin.PasswordHash);
                    cmd.Parameters.AddWithValue("@Role", admin.Role);
                    cmd.Parameters.AddWithValue("@Phone", admin.Phone);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(admin);
        }

        // ================= DELETE =================

        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_delete", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AdminId", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                TempData["Success"] = "Admin deleted successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ================= FORGOT PASSWORD =================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email, string newPassword)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_admin_reset_password", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", newPassword);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        return RedirectToAction("Login");
                    else
                        ViewBag.Error = "Email not found";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View();
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ================= MODULE REDIRECTS =================

        public IActionResult Menu() => RedirectToAction("Index", "Menu");
        public IActionResult Table() => RedirectToAction("Index", "Table");
        public IActionResult Orders() => RedirectToAction("Index", "Order");
        public IActionResult Billing() => RedirectToAction("Index", "Billing");
        public IActionResult Payment() => RedirectToAction("Index", "Payment");
        public IActionResult Feedback() => RedirectToAction("Index", "Feedback");
        public IActionResult Staff() => RedirectToAction("Index", "Staff");
        public IActionResult Reports() => RedirectToAction("Index", "Reports");
    }
}
       