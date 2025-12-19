using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyWebApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public string PageLoadMessage { get; set; }


    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        PageLoadMessage = $"This page was loaded on {DateTime.Now.ToString("f")}";
        double totalAmount = 100.00;
        double discount = 100.00;
    
        if (totalAmount - discount == 0.0d) 
        {
            Console.WriteLine("Balance is zero.");
        }
    }
}
