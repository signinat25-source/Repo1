using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace MyWebApp.Pages
{
    public class ProductsModel : PageModel
    {
        // This is our "database" for now
        public List<string> ProductNames { get; set; }

        public void OnGet(string userInput)
        {
            var connectionString = "Server=localhost;Database=TestDb;User Id=sa;Password=Password123;";

        using (SqlConnection connection = new SqlConnection(connectionString + ";Encrypt=true;")) // Enforce encryption in SQL connection string
        {
            connection.Open();

            string query = "SELECT * FROM Users WHERE Username = '" + userInput + "'";

            SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteReader();
        }
        }
    }
}