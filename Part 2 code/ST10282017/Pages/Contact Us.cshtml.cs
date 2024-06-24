using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class Contact_UsModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string ArtisanName { get; set; }

        [BindProperty]
        public string ArtworkInterested { get; set; }

        public IActionResult OnPost()
        {
            // Connection string for your database
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            // SQL query to insert data into the Client table
            //(Sheriff, 2021)
            string sql = "INSERT INTO Client (ClientName, ClientEmail, ArtisanName, InterestedArtwork) " +
                         "VALUES (@ClientName, @ClientEmail, @ArtisanName, @InterestedArtwork)";

            // Create and open a connection to the database
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Create a SqlCommand object with the SQL query and connection
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    // Add parameters to the command
                    command.Parameters.AddWithValue("@ClientName", Name);
                    command.Parameters.AddWithValue("@ClientEmail", Email);
                    command.Parameters.AddWithValue("@ArtisanName", ArtisanName);
                    command.Parameters.AddWithValue("@InterestedArtwork", ArtworkInterested);

                    // Execute the SQL command
                    int rowsAffected = command.ExecuteNonQuery();

                    // Check if any rows were affected (indicating successful insertion)
                    if (rowsAffected > 0)
                    {
                        // Redirect to a success page or display a success message
                        return RedirectToPage("/Contact Us");
                    }
                    else
                    {
                        // If no rows were affected, there was an error
                        // You can handle the error as per your application's requirements
                        return RedirectToPage("/Error");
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


