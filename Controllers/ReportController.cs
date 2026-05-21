using CavelandRestaurant.Models.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace CavelandRestaurant.Controllers
{
    public class ReportController : Controller
    {
        private readonly IConfiguration _configuration;

        public ReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }
         

            // ===================== INDEX =====================
            public IActionResult Index()
            {
                return View();
            }

            // ===================== CUSTOMER REPORT =====================
            public IActionResult ExportCustomersExcel()
            {
                DataTable dt = GetData("sp_GetAllCustomers", null);
                return ExportToExcel(dt, "Customers_Report.xlsx");
            }

            // ===================== ORDER REPORT =====================
            public IActionResult ExportOrdersExcel()
            {
                DataTable dt = GetData("sp_GetAllOrders", null);
                return ExportToExcel(dt, "Orders_Report.xlsx");
            }

            // ===================== BILLING REPORT =====================
            public IActionResult ExportBillingExcel()
            {
                DataTable dt = GetData("sp_GetAllBilling", null);
                return ExportToExcel(dt, "Billing_Report.xlsx");
            }

            // ===================== RESERVATION REPORT =====================
            public IActionResult ExportReservationsExcel()
            {
                DataTable dt = GetData("sp_GetAllReservations", null);
                return ExportToExcel(dt, "Reservations_Report.xlsx");
            }

            // ===================== FEEDBACK REPORT =====================
            public IActionResult ExportFeedbackExcel()
            {
                DataTable dt = GetData("sp_GetAllFeedback", null);
                return ExportToExcel(dt, "Feedback_Report.xlsx");
            }

            // ===================== STAFF REPORT =====================
            public IActionResult ExportStaffExcel()
            {
                DataTable dt = GetData("sp_GetAllStaff", null);
                return ExportToExcel(dt, "Staff_Report.xlsx");
            }

            // ===================== COMMON DB METHOD =====================
            private DataTable GetData(string spName, SqlParameter[] parameters)
            {
                DataTable dt = new DataTable();

                using (SqlConnection con =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
                return dt;
            }

            // ===================== EXCEL EXPORT =====================
            private IActionResult ExportToExcel(DataTable dt, string fileName)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report");

                    using (MemoryStream ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);
                        return File(
                            ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileName
                        );
                    }
                }
            }
        


    // ================= DAILY SALES =================
    public IActionResult DailySales(DateTime? date)
        {
            List<DailySalesReport> list = new List<DailySalesReport>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Report_DailySales", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Date", date ?? DateTime.Today);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new DailySalesReport
                    {
                        OrderId = Convert.ToInt32(dr["OrderId"]),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        TotalAmount = Convert.ToDecimal(dr["TotalAmount"]),
                        Tax = Convert.ToDecimal(dr["Tax"]),
                        GrandTotal = Convert.ToDecimal(dr["GrandTotal"])
                    });
                }
            }
            return View(list);
        }

        // ================= MONTHLY SALES =================
        public IActionResult MonthlySales(int year)
        {
            List<MonthlySalesReport> list = new List<MonthlySalesReport>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Report_MonthlySales", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Year", year);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new MonthlySalesReport
                    {
                        MonthName = dr["MonthName"].ToString(),
                        TotalOrders = Convert.ToInt32(dr["TotalOrders"]),
                        TotalRevenue = Convert.ToDecimal(dr["TotalRevenue"])
                    });
                }
            }
            return View(list);
        }

        // ================= CUSTOM RANGE =================
        public IActionResult CustomRange(DateTime fromDate, DateTime toDate)
        {
            List<CustomRangeReport> list = new List<CustomRangeReport>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Report_CustomRange", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new CustomRangeReport
                    {
                        OrderId = Convert.ToInt32(dr["OrderId"]),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        GrandTotal = Convert.ToDecimal(dr["GrandTotal"]),
                        PaymentMethod = dr["PaymentMethod"].ToString(),
                        PaymentStatus = dr["PaymentStatus"].ToString()
                    });
                }
            }
            return View(list);
        }

        // ================= PAYMENTS =================
        public IActionResult Payments()
        {
            List<PaymentReport> list = new List<PaymentReport>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Report_Payments", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new PaymentReport
                    {
                        PaymentId = Convert.ToInt32(dr["PaymentId"]),
                        BillId = Convert.ToInt32(dr["BillId"]),
                        PaymentMethod = dr["PaymentMethod"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"]),
                        PaymentStatus = dr["PaymentStatus"].ToString(),
                        PaymentDate = Convert.ToDateTime(dr["PaymentDate"])
                    });
                }
            }
            return View(list);
        }

        // ================= RESERVATIONS =================
        public IActionResult Reservations()
        {
            List<ReservationReport> list = new List<ReservationReport>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Report_Reservations", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new ReservationReport
                    {
                        ReservationId = Convert.ToInt32(dr["ReservationId"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        TableNumber = Convert.ToInt32(dr["TableNumber"]),
                        ReservationDate = Convert.ToDateTime(dr["ReservationDate"]),
                        Status = dr["Status"].ToString()
                    });
                }
            }
            return View(list);
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportDailySalesExcel()
        {
            var data = DailySales(DateTime.Today) as ViewResult;
            var list = (List<DailySalesReport>)data.Model;

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("DailySales");

            ws.Cell(1, 1).Value = "OrderId";
            ws.Cell(1, 2).Value = "Customer";
            ws.Cell(1, 3).Value = "Total";
            ws.Cell(1, 4).Value = "Tax";
            ws.Cell(1, 5).Value = "GrandTotal";

            int row = 2;
            foreach (var item in list)
            {
                ws.Cell(row, 1).Value = item.OrderId;
                ws.Cell(row, 2).Value = item.CustomerName;
                ws.Cell(row, 3).Value = item.TotalAmount;
                ws.Cell(row, 4).Value = item.Tax;
                ws.Cell(row, 5).Value = item.GrandTotal;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "DailySales.xlsx");
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportDailySalesPdf()
        {
            var data = DailySales(DateTime.Today) as ViewResult;
            var list = (List<DailySalesReport>)data.Model;

            using var stream = new MemoryStream();
            Document doc = new Document();
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            doc.Add(new Paragraph("Daily Sales Report\n\n"));

            PdfPTable table = new PdfPTable(5);
            table.AddCell("OrderId");
            table.AddCell("Customer");
            table.AddCell("Total");
            table.AddCell("Tax");
            table.AddCell("Grand Total");

            foreach (var item in list)
            {
                table.AddCell(item.OrderId.ToString());
                table.AddCell(item.CustomerName);
                table.AddCell(item.TotalAmount.ToString());
                table.AddCell(item.Tax.ToString());
                table.AddCell(item.GrandTotal.ToString());
            }

            doc.Add(table);
            doc.Close();

            return File(stream.ToArray(), "application/pdf", "DailySales.pdf");
        }
    }
}
