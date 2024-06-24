using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class ArtisansOrdersModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public List<Transaction> Orders { get; set; }

        public ArtisansOrdersModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult OnGet()
        {
            string username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                // If the user is not signed in, redirect to the sign-in page
                return RedirectToPage("/SignIncshtml");
            }

            // Fetch orders from the Transactions table where the ArtisanName matches the signed-in username
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                //displaying all the columns from my transactions table
                //(Sheriff, 2021):
                string sql = "SELECT * FROM Transactions WHERE ArtisanName = @username";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        Orders = new List<Transaction>();
                        while (reader.Read())
                        {
                            Transaction transaction = new Transaction
                            {
                                TransactionID = reader.GetInt32(0),
                                UserName = reader.GetString(1),
                                ArtworkName = reader.GetString(2),
                                ArtisanName = reader.GetString(3),
                                ArtworkPrice = reader.GetInt32(4),
                                Shipped = reader.IsDBNull(5) ? false : reader.GetBoolean(5) // Handle NULL values
                            };
                            Orders.Add(transaction);
                        }
                    }
                }
            }

            return Page();
        }

        public IActionResult OnPostOrderProcessed(int orderId)
        {
            // Update shipped status in the database
            UpdateShippedStatus(orderId, true); // Set shipped status to true

            // Redirect back to the ArtisansOrders page
            return RedirectToPage("/ArtisansOrders");
        }

        private void UpdateShippedStatus(int orderId, bool shipped)
        {
            // Update shipped status in the database
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                //updating my table to display the shipment status when the "process order" button is clicked 
                //(Sheriff, 2021):
                string sql = "UPDATE Transactions SET Shipped = @shipped WHERE TransactionID = @orderId";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@shipped", shipped);
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.ExecuteNonQuery();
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


