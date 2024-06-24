using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    public class ArtisanModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public ArtisanModel(IConfiguration configuration)
        {
            _configuration = configuration;
            ListArtworks = new List<Artwork>();
        }

        public List<Artwork> ListArtworks { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string EmailAddress { get; set; }

        public void OnGet()
        {
            // Retrieve user information from session
            Username = HttpContext.Session.GetString("Username");
            Password = HttpContext.Session.GetString("Password");
            EmailAddress = HttpContext.Session.GetString("EmailAddress");

            // Only load artworks if the user is authenticated
            if (!string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password) && !string.IsNullOrEmpty(EmailAddress))
            {
                LoadArtworks();
            }


        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //deleting from my artisan table
                    //(Sheriff, 2021)
                    string sql = "DELETE FROM artisan WHERE ArtisanID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                // Reload the artworks after deletion
                LoadArtworks();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return RedirectToPage(); // Redirect to refresh the page
        }

        public IActionResult OnPostSignOut()
        {
            // Clear session data
            HttpContext.Session.Clear();

            // Redirect to the sign-in page
            return RedirectToPage("/Artisan");
        }


        private void LoadArtworks()
        {
            try
            {
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //displaying the columns in my artisan table
                    //(Sheriff, 2021)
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
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public class Artwork
        {
            public int ArtisanID { get; set; }
            public string ArtworkName { get; set; }
            public string ArtisanName { get; set; }
            public int ArtworkPrice { get; set; }
            public byte[] ArtworkImage { get; set; }
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].


