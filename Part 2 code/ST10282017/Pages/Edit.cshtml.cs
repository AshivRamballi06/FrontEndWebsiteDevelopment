using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class EditModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public EditModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public string ArtworkName { get; set; }

        [BindProperty]
        public string ArtisanName { get; set; }

        [BindProperty]
        public int ArtworkPrice { get; set; }

        [BindProperty]
        public IFormFile ArtworkImage { get; set; }

        [BindProperty]
        public int ArtisanID { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                //reading the information from the artisan table 
                //(Sheriff, 2021)
                string sql = "SELECT ArtworkName, ArtisanName, ArtworkPrice, ArtworkImage FROM artisan WHERE ArtisanID = @Id";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            ArtworkName = reader.GetString(0);
                            ArtisanName = reader.GetString(1);
                            ArtworkPrice = reader.GetInt32(2);
                            ArtisanID = id;
                        }
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            byte[] imageBytes = null;
            if (ArtworkImage != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await ArtworkImage.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }
            }

            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                //allows the artisan to update their artworks name, artisan name, price and image 
                //(Sheriff, 2021)
                string sql = "UPDATE artisan SET ArtworkName = @ArtworkName, ArtisanName = @ArtisanName, ArtworkPrice = @ArtworkPrice" +
                             (imageBytes != null ? ", ArtworkImage = @ArtworkImage" : "") + " WHERE ArtisanID = @Id";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ArtworkName", ArtworkName);
                    command.Parameters.AddWithValue("@ArtisanName", ArtisanName);
                    command.Parameters.AddWithValue("@ArtworkPrice", ArtworkPrice);
                    command.Parameters.AddWithValue("@Id", ArtisanID);
                    if (imageBytes != null)
                    {
                        command.Parameters.AddWithValue("@ArtworkImage", imageBytes);
                    }
                    await command.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage("/My Work Page");
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].

