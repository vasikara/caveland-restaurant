using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CavelandRestaurant.Models;

namespace CavelandRestaurant.Controllers
{
    public class MenuController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public MenuController(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        SqlConnection GetConnection()
        {
            return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }

        public IActionResult Index()
        {
            List<Menu> list = new();

            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_menu_getall", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Menu
                {
                    MenuId = (int)dr["MenuId"],
                    ItemName = dr["ItemName"].ToString(),
                    Category = dr["Category"].ToString(),
                    Price = (decimal)dr["Price"],
                    Description = dr["Description"].ToString(),
                    ImagePath = dr["ImagePath"].ToString(),
                    IsAvailable = (bool)dr["IsAvailable"]
                });
            }
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Menu model)
        {
            try
            {
                if (model.ImageFile != null)
                {
                    string folder = Path.Combine(_env.WebRootPath, "uploads/menu");
                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                    string path = Path.Combine(folder, fileName);

                    using var fs = new FileStream(path, FileMode.Create);
                    model.ImageFile.CopyTo(fs);

                    model.ImagePath = "/uploads/menu/" + fileName;
                }

                using SqlConnection con = GetConnection();
                SqlCommand cmd = new("sp_menu_insert", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Category", model.Category);
                cmd.Parameters.AddWithValue("@Price", model.Price);
                cmd.Parameters.AddWithValue("@Description", model.Description);
                cmd.Parameters.AddWithValue("@ImagePath", model.ImagePath);
                cmd.Parameters.AddWithValue("@IsAvailable", model.IsAvailable);

                con.Open();
                cmd.ExecuteNonQuery();

                return RedirectToAction("Index");
            }
            catch
            {
                ViewBag.error = "Error while saving menu";
                return View(model);
            }
        }

        public IActionResult Edit(int id)
        {
            Menu model = new();

            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_menu_getbyid", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MenuId", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                model.MenuId = (int)dr["MenuId"];
                model.ItemName = dr["ItemName"].ToString();
                model.Category = dr["Category"].ToString();
                model.Price = (decimal)dr["Price"];
                model.Description = dr["Description"].ToString();
                model.ImagePath = dr["ImagePath"].ToString();
                model.IsAvailable = (bool)dr["IsAvailable"];
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Menu model)
        {
            try
            {
                if (model.ImageFile != null)
                {
                    string folder = Path.Combine(_env.WebRootPath, "uploads/menu");
                    string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                    string path = Path.Combine(folder, fileName);

                    using var fs = new FileStream(path, FileMode.Create);
                    model.ImageFile.CopyTo(fs);

                    model.ImagePath = "/uploads/menu/" + fileName;
                }

                using SqlConnection con = GetConnection();
                SqlCommand cmd = new("sp_menu_update", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MenuId", model.MenuId);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Category", model.Category);
                cmd.Parameters.AddWithValue("@Price", model.Price);
                cmd.Parameters.AddWithValue("@Description", model.Description);
                cmd.Parameters.AddWithValue("@ImagePath", model.ImagePath);
                cmd.Parameters.AddWithValue("@IsAvailable", model.IsAvailable);

                con.Open();
                cmd.ExecuteNonQuery();

                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        public IActionResult CustomerMenu()
        {
            List<Menu> list = new();

            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_menu_getall", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Menu
                {
                    MenuId = (int)dr["MenuId"],
                    ItemName = dr["ItemName"].ToString(),
                    Category = dr["Category"].ToString(),
                    Price = (decimal)dr["Price"],
                    Description = dr["Description"].ToString(),
                    ImagePath = dr["ImagePath"].ToString(),
                    IsAvailable = (bool)dr["IsAvailable"]
                });
            }

            return View(list);
        }


        public IActionResult Delete(int id)
        {
            using SqlConnection con = GetConnection();
            SqlCommand cmd = new("sp_menu_delete", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MenuId", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}
