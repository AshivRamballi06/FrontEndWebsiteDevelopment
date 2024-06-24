using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class AddArtworkModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public AddArtworkModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        [Required]
        public string ArtworkName { get; set; }

        [BindProperty]
        [Required]
        public string ArtisanName { get; set; }

        [BindProperty]
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number.")]
        public decimal ArtworkPrice { get; set; }

        [BindProperty]
        [Required]
        public IFormFile ArtworkImage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Adding an image to the database
            byte[] imageBytes;
            using (var memoryStream = new MemoryStream())
            {
                await ArtworkImage.CopyToAsync(memoryStream);
                imageBytes = memoryStream.ToArray();
            }

            // Insert artwork data into the database
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"; using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = "INSERT INTO artisan (ArtworkName, ArtisanName, ArtworkPrice, ArtworkImage) VALUES (@ArtworkName, @ArtisanName, @ArtworkPrice, @ArtworkImage)";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ArtworkName", ArtworkName);
                    command.Parameters.AddWithValue("@ArtisanName", ArtisanName);
                    command.Parameters.AddWithValue("@ArtworkPrice", ArtworkPrice);
                    command.Parameters.AddWithValue("@ArtworkImage", imageBytes);
                    await command.ExecuteNonQueryAsync();
                }
            }

            // Redirect to My_Work_Page after adding artwork
            return RedirectToPage("/My Work Page");
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.

