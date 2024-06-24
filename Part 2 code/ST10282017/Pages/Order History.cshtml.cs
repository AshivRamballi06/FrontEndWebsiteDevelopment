using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class Order_HistoryModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<Order_HistoryModel> _logger;

        public Order_HistoryModel(IConfiguration configuration, ILogger<Order_HistoryModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
            UserOrders = new List<Transaction>();
        }

        public List<Transaction> UserOrders { get; set; }
        public string Username { get; set; }

        public void OnGet()
        //only display the orders for those of the ones whose signed in username and the username in the databse match
        {
            Username = HttpContext.Session.GetString("Username"); // Set the Username property
            _logger.LogInformation($"Username from session: {Username}");

            if (!string.IsNullOrEmpty(Username))
            {
                GetOrdersForUser(Username);
            }
            else
            {
                _logger.LogWarning("Username is null or empty.");
            }
        }

        private void GetOrdersForUser(string username)
        {
            string connectionString = "Server=tcp:cldvpoest10282017.database.windows.net,1433;Initial Catalog=CLDVpoe;Persist Security Info=False;User ID=cldvpoest10282017;Password=AshivCLDV1#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //display everything in the transacrions table
                    //(Sheriff, 2021)
                    string sql = "SELECT * FROM Transactions WHERE UserName = @UserName";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", username);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transaction order = new Transaction
                                {
                                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                                    ArtworkName = reader.GetString(reader.GetOrdinal("ArtworkName")),
                                    ArtworkPrice = reader.GetInt32(reader.GetOrdinal("ArtworkPrice")),
                                    TransactionID = reader.GetInt32(reader.GetOrdinal("TransactionID")),
                                    Shipped = reader.GetBoolean(5)
                                };
                                UserOrders.Add(order);
                            }
                        }
                    }
                }
                _logger.LogInformation($"Number of orders found: {UserOrders.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving orders: {ex.Message}");
            }
        }
    }

    public class Transaction
    {
        public string UserName { get; set; }
        public string ArtworkName { get; set; }
        public string ArtisanName { get; set; }
        public int ArtworkPrice { get; set; } // Keep as int
        public int TransactionID { get; set; }
        public bool Shipped { get; set; }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Sheriff, P., 2021. CRUD in HTML, JavaScript, and jQuery. [Online]
//Available at: https://www.codemag.com/article/1511031/CRUD-in-HTML-JavaScript-and-jQuery
//[Accessed 16 May 2024].

