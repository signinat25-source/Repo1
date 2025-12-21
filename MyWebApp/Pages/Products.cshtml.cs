using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace MyWebApp.Pages
{
    public class ProductsModel : PageModel
    {
        // This is our "database" for now
        public List<string> ProductNames { get; set; } = new();

        public void OnGet([FromQuery] string? search)
        {
            // In a real app, this would be a database call
            ProductNames = new List<string>
            {
                "Product A (Blue)",
                "Product B (Red)",
                "Product C (Green)"
            };

            // 🚩 INTENTIONAL VULNERABILITY FOR CODEQL (SQL Injection)
            // The 'search' value comes from the query string: /Products?search=...
            // CodeQL should flag concatenation of untrusted data into an SQL command.
            var connString = "Server=localhost;Database=TestDb;Trusted_Connection=True;";

            using var conn = new SqlConnection(connString);
            conn.Open();

            // ❌ Unsafe: user-controlled input directly concatenated into SQL
            // Example payload to exercise: /Products?search=' OR 1=1 --
            var query = "SELECT * FROM Products WHERE Name LIKE '%" + (search ?? "") + "%'";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            // We don't need the results; this call exists only to trigger the alert.
        }
    }
}
