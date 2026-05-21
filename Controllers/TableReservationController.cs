using CavelandRestaurant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CavelandRestaurant.Controllers
{
    public class TableReservationController : Controller
    {
        private readonly IConfiguration _configuration;

        public TableReservationController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            List<TableReservation> list = new List<TableReservation>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_TableReservation_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TableReservation
                    {
                        ReservationId = Convert.ToInt32(dr["ReservationId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        Email = dr["Email"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        ReservationDate = Convert.ToDateTime(dr["ReservationDate"]),
                        ReservationTime = (TimeSpan)dr["ReservationTime"],
                        NumberOfGuests = Convert.ToInt32(dr["NumberOfGuests"]),
                        TableType = dr["TableType"].ToString(),
                        Status = dr["Status"].ToString()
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
        public IActionResult Create(TableReservation model)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_TableReservation_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    cmd.Parameters.AddWithValue("@ReservationDate", model.ReservationDate);
                    cmd.Parameters.AddWithValue("@ReservationTime", model.ReservationTime);
                    cmd.Parameters.AddWithValue("@NumberOfGuests", model.NumberOfGuests);
                    cmd.Parameters.AddWithValue("@TableType", model.TableType);
                    cmd.Parameters.AddWithValue("@Status", "Pending");

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["success"] = "Reservation created successfully";
                return RedirectToAction("Index");
            }
            catch
            {
                ViewBag.Error = "Reservation failed";
                return View(model);
            }
        }

        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            TableReservation model = new TableReservation();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_TableReservation_GetById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReservationId", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    model.ReservationId = id;
                    model.CustomerName = dr["CustomerName"].ToString();
                    model.Email = dr["Email"].ToString();
                    model.Phone = dr["Phone"].ToString();
                    model.ReservationDate = Convert.ToDateTime(dr["ReservationDate"]);
                    model.ReservationTime = (TimeSpan)dr["ReservationTime"];
                    model.NumberOfGuests = Convert.ToInt32(dr["NumberOfGuests"]);
                    model.Status = dr["Status"].ToString();
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(TableReservation model)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_TableReservation_Update", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationId", model.ReservationId);
                cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@Phone", model.Phone);
                cmd.Parameters.AddWithValue("@ReservationDate", model.ReservationDate);
                cmd.Parameters.AddWithValue("@ReservationTime", model.ReservationTime);
                cmd.Parameters.AddWithValue("@NumberOfGuests", model.NumberOfGuests);
                cmd.Parameters.AddWithValue("@TableType", model.TableType);
                cmd.Parameters.AddWithValue("@Status", model.Status);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        //Details
        public IActionResult Details(int id)
        {
            TableReservation model = new TableReservation();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_TableReservation_GetById", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReservationId", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.ReservationId = Convert.ToInt32(dr["ReservationId"]);
                        model.CustomerName = dr["CustomerName"].ToString();
                        model.Email = dr["Email"].ToString();
                        model.Phone = dr["Phone"].ToString();
                        model.ReservationDate = Convert.ToDateTime(dr["ReservationDate"]);
                        model.ReservationTime = TimeSpan.Parse(dr["ReservationTime"].ToString());
                        model.NumberOfGuests = Convert.ToInt32(dr["NumberOfGuests"]);
                        model.TableType = dr["TableType"].ToString();
                        model.Status = dr["Status"].ToString();
                        model.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return RedirectToAction("Index");
            }
        }


        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_TableReservation_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReservationId", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}
