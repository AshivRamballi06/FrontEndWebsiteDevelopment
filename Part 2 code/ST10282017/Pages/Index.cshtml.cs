using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        // Error message property
        public string ErrorMessage { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string RepeatPassword { get; set; }

        [BindProperty]
        public string EmailAddress { get; set; }

        public void OnGet()
        {
            try
            {
                // Perform any necessary operations here

                // Assign success message if no exception occurs
                ErrorMessage = "Welcome to the sign-up page!";
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while processing your request. Please try again later.";
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {

                return Page();
            }

            try
            {
                string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //(Sheriff, 2021):
                    connection.Open();
                    string sql = "INSERT INTO profile (Username, Password, RepeatPassword, EmailAddress) VALUES (@Username, @Password, @RepeatPassword, @EmailAddress)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Username", Username);
                        command.Parameters.AddWithValue("@Password", Password);
                        command.Parameters.AddWithValue("@RepeatPassword", RepeatPassword);
                        command.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                        command.ExecuteNonQuery(); // Execute the SQL command to insert data
                    }
                }


                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                // If an error occurs, add an error to ModelState and return the page with the error message
                ModelState.AddModelError("", "An error occurred while signing up. Please try again later.");
                return Page();
            }
        }

    }


    public class Profile
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RepeatPassword { get; set; }
        public string EmailAddress { get; set; }
    }
}
//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].
