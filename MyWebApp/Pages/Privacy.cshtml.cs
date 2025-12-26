using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient; // IMPORTANT

namespace MyWebApp.Pages;

public class PrivacyModel : PageModel
{
    private readonly ILogger<PrivacyModel> _logger;

    public PrivacyModel(ILogger<PrivacyModel> logger)
    {
        _logger = logger;
    }

    public void OnGet(string userInput)
    {
       
        var connectionString = "Server=localhost;Database=TestDb;User Id=sa;Password=Password123;";

        using (SqlConnection connection = new SqlConnection(connectionString + "Encrypt=true;")) // Enforce encryption in transit to prevent man-in-the-middle attacks
        {
            connection.Open();

            string query = "SELECT * FROM Users WHERE Username = '" + userInput + "'";

            SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteReader();
        }
    }
}