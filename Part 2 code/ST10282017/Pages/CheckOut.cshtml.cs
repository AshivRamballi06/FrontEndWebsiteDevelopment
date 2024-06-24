using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class CheckOutModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CheckOutModel(IConfiguration configuration)
        {
            _configuration = configuration;
            CartItems = new List<Artwork>();
        }

        public List<Artwork> CartItems { get; set; }
        public decimal TotalAmount { get; set; }
        public List<Artwork> ListArtworks { get; set; } = new List<Artwork>();
        public int Price { get; set; }
        public string ArtworkName { get; set; }

        public int ArtworkPrice { get; set; }
        public void OnGet()
        {
            string username = HttpContext.Session.GetString("Username");
            if (username != null)
            {
                CartItems = HttpContext.Session.Get<List<Artwork>>("Cart") ?? new List<Artwork>();
                TotalAmount = CalculateTotal();

                // Store artwork name and price for the first item in the session for payment
                if (CartItems.Any())
                {
                    var firstItem = CartItems.First();
                    HttpContext.Session.SetString("ArtworkName", firstItem.ArtworkName);
                    HttpContext.Session.SetString("ArtisanName", firstItem.ArtisanName);
                    HttpContext.Session.SetString("ArtworkPrice", firstItem.ArtworkPrice.ToString());
                    ArtworkPrice = HttpContext.Session.GetInt32("ArtworkPrice") ?? 0;
                }
            }
            else
            {
                Page();
            }
        }
        public IActionResult OnPostConfirmOrder(int id)
        {
            // Confirm order and remove artwork from the database
            try
            {
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //deleting from my databse whwre ArtisanID matched the id on my page
                    //(Sheriff, 2021)
                    string sql = "DELETE FROM artisan WHERE ArtisanID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                HttpContext.Session.Remove("Cart");
                LoadArtworks(); // Reload artworks after deletion
                return RedirectToPage("/Payment");

            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine($"Error deleting artwork from database: {ex.Message}");
                return Page();
            }
        }



        private void LoadArtworks()
        {
            try
            {
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM artisan";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            ListArtworks.Clear();
                            while (reader.Read())
                            {
                                Artwork artwork = new Artwork
                                {
                                    ArtisanID = reader.GetInt32(0),
                                    ArtworkName = reader.GetString(1),
                                    ArtisanName = reader.GetString(2),
                                    ArtworkPrice = reader.GetInt32(3),
                                    ArtworkImage = (byte[])reader.GetValue(4)
                                };
                                ListArtworks.Add(artwork);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        //calculation to calculate the total of all items in the cart
        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in CartItems)
            {
                total += item.ArtworkPrice;
            }
            return total;
        }
    }
}


//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].


