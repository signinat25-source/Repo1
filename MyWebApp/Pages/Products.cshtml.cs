using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace MyWebApp.Pages
{
    public class ProductsModel : PageModel
    {
        public List<string> ProductNames { get; set; } = new();

        public void OnGet()
        {
            ProductNames = new() { "Product A (Blue)", "Product B (Red)", "Product C (Green)" };

            var connString = "Server=localhost;Database=TestDb;Trusted_Connection=True;Encrypt=false;"; // keep insecure for previous alert
            using var conn = new SqlConnection(connString);
            conn.Open();

            // 🚩 NEW explicit untrusted source
            var search = HttpContext.Request.Query["search"].ToString();

            // 🚩 INTENTIONAL SQL INJECTION (new sink & line)
            var query = "SELECT * FROM Products WHERE Name LIKE '%" + search + "%'";
            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
        }
    }
}
