using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022)
    public class SignInModel : PageModel
    {
        public string SignInMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string username = Request.Form["Username"];
            string password = Request.Form["Password"];

            if (IsUserAuthenticated(username, password))
            {
                return RedirectToPage("/DisplayUserInfo", new { username = username });
            }
            else
            {
                SignInMessage = "Invalid username or password.";
                return Page();
            }
        }

        private bool IsUserAuthenticated(string username, string password)
        {
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            // Query to check if the username and password match a record in the database
            //(Sheriff, 2021)
            string query = "SELECT COUNT(*) FROM profile WHERE Username = @Username AND Password = @Password";

            // Using SqlConnection and SqlCommand to execute the query
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters to prevent SQL injection
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password); // Remember to hash passwords in a real application

                    // ExecuteScalar returns the first column of the first row of the result set
                    // If the count is greater than 0, it means the user exists
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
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

