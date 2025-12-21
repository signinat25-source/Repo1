
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient; // ✅ switched to Microsoft.Data.SqlClient

namespace MyWebApp.Pages
{
    public class ProductsModel : PageModel
    {
        public List<string> ProductNames { get; set; } = new();

        public void OnGet([FromQuery] string? search)
        {
            ProductNames = new List<string>
            {
                "Product A (Blue)",
                "Product B (Red)",
                "Product C (Green)"
            };

            // 🚩 INTENTIONAL VULNERABILITY FOR CODEQL (SQL Injection)
            var connString = "Server=localhost;Database=TestDb;Trusted_Connection=True;";

            using var conn = new SqlConnection(connString);
            conn.Open();

            // ❌ Unsafe: concatenation of untrusted input into SQL
            var query = "SELECT * FROM Products WHERE Name LIKE '%" + (search ?? "") + "%'";

            var unsafeQuery2 = "SELECT * FROM Products WHERE Description LIKE '%" + (search ?? "") + "%'";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
        }
    }
}
