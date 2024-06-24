using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class PaymentModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public PaymentModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Username { get; set; }
        public string ArtworkName { get; set; }
        public string ArtisanName { get; set; } // Add ArtisanName property
        public int ArtworkPrice { get; set; }

        //deisplaying the username, artwork name, artisan name and artwork price from the checkout page
        public void OnGet()
        {
            // Get username, artwork name, artisan name, and artwork price from session
            Username = HttpContext.Session.GetString("Username");
            ArtworkName = HttpContext.Session.GetString("ArtworkName");
            ArtisanName = HttpContext.Session.GetString("ArtisanName");
            ArtworkPrice = HttpContext.Session.Get<int>("ArtworkPrice");
        }

        public IActionResult OnPostPayNow()
        {
            try
            {
                string username = HttpContext.Session.GetString("Username");
                string artworkName = HttpContext.Session.GetString("ArtworkName");
                string artisanName = HttpContext.Session.GetString("ArtisanName");
                int artworkPrice = HttpContext.Session.Get<int>("ArtworkPrice");

                // Insert transaction details into database
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //(Sheriff, 2021)
                    string sql = "INSERT INTO Transactions (UserName, ArtworkName, ArtisanName, ArtworkPrice) VALUES (@Username, @ArtworkName, @ArtisanName, @ArtworkPrice)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@ArtworkName", artworkName);
                        command.Parameters.AddWithValue("@ArtisanName", artisanName);
                        command.Parameters.AddWithValue("@ArtworkPrice", artworkPrice);
                        command.ExecuteNonQuery();
                    }
                }

                // Clear the session variables
                HttpContext.Session.Remove("CartItems");

                // Redirect to thank you page
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine($"Error saving transaction: {ex.Message}");
                return Page();
            }
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].

