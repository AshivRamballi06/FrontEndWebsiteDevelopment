using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class ContactRequestsModel : PageModel
    {
        public List<ContactRequest> Requests { get; set; }

        public IActionResult OnGet()
        {
            string username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                // If the user is not signed in, redirect to the sign-in page
                return RedirectToPage("/SignIncshtml");
            }

            // Fetch requests from the Client table where the ArtisanName matches the signed-in username
            //(Sheriff,2021)
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            string sql = "SELECT * FROM Client WHERE ArtisanName = @username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        Requests = new List<ContactRequest>();

                        while (reader.Read())
                        {
                            ContactRequest request = new ContactRequest
                            {
                                ClientName = reader.GetString(1),
                                ClientEmail = reader.GetString(2),
                                ArtisanName = reader.GetString(3),
                                InterestedArtwork = reader.GetString(4)
                            };
                            Requests.Add(request);
                        }
                    }
                }
            }

            return Page();
        }
    }

    public class ContactRequest
    {
        public string ClientName { get; set; }
        public string ClientEmail { get; set; }
        public string ArtisanName { get; set; }
        public string InterestedArtwork { get; set; }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].

