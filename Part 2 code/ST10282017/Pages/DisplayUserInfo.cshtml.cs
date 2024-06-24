using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class DisplayUserInfoModel : PageModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string EmailAddress { get; set; }

        public void OnGet(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                ModelState.AddModelError("", "Username is required.");
                return;
            }

            Username = username;

            try
            {
                FetchUserInfo(username);
                // Store user information in session
                HttpContext.Session.SetString("Username", Username);
                HttpContext.Session.SetString("Password", Password);
                HttpContext.Session.SetString("EmailAddress", EmailAddress);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred while fetching user info: {ex.Message}");
            }
        }

        private void FetchUserInfo(string username)
        {
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            //(Sheriff, 2021)
            //shows the users ur=sername, password and email from the profile table 
            string query = "SELECT Password, EmailAddress FROM profile WHERE UserName = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Password = reader["Password"]?.ToString();
                            EmailAddress = reader["EmailAddress"]?.ToString();
                        }
                        else
                        {
                            ModelState.AddModelError("", "User not found.");
                        }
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

