using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class My_Work_PageModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public My_Work_PageModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Artwork> Artworks { get; private set; }

        public void OnGet()
        {
            LoadArtworks();
        }

        public IActionResult OnPostAddToCart(string artworkName)
        {
            LoadArtworks();

            var artwork = Artworks.FirstOrDefault(a => a.ArtworkName == artworkName);
            if (artwork != null)
            {
                var cart = HttpContext.Session.Get<List<Artwork>>("Cart") ?? new List<Artwork>();
                cart.Add(artwork);
                HttpContext.Session.Set("Cart", cart);
            }
            //redirect my page to the cart page when the add to cart button is clicked, but the user must be signed in first otherwise it will make them sign in 
            return RedirectToPage("/Cart");
        }

        private void LoadArtworks()
        {
            Artworks = new List<Artwork>();

            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                //displaying the artworks from my artisan databse
                //(Sheriff, 2021)
                string sql = "SELECT ArtisanID, ArtworkName, ArtisanName, ArtworkPrice, ArtworkImage FROM artisan";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Artworks.Add(new Artwork
                        {
                            ArtisanID = (int)reader["ArtisanID"],
                            ArtworkName = reader["ArtworkName"].ToString(),
                            ArtisanName = reader["ArtisanName"].ToString(),
                            ArtworkPrice = (int)reader["ArtworkPrice"],
                            ArtworkImage = (byte[])reader["ArtworkImage"]
                        });
                    }
                }
            }
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].

