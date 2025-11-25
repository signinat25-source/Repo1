using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyWebApp.Pages
{
    public class ProductsModel : PageModel
    {
        // This is our "database" for now
        public List<string> ProductNames { get; set; }

        public void OnGet()
        {
            // In a real app, this would be a database call
            ProductNames = new List<string>
            {
                "Product A (Blue)",
                "Product B (Red)",
                "Product C (Green)"
            };
        }
    }
}