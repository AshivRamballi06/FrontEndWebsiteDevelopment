using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ST10282017.Pages
{
    //(Mrzyglod, 2022):
    public class CartModel : PageModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string EmailAddress { get; set; }
        public List<Artwork> CartItems { get; set; } // Add this property

        public void OnGet()
        {
            // Retrieve user information from session
            Username = HttpContext.Session.GetString("Username");
            Password = HttpContext.Session.GetString("Password");
            EmailAddress = HttpContext.Session.GetString("EmailAddress");

            // Retrieve cart items from session
            CartItems = HttpContext.Session.Get<List<Artwork>>("Cart") ?? new List<Artwork>();

            // Logging for debugging
            Console.WriteLine($"Username: {Username}, Password: {Password}, EmailAddress: {EmailAddress}");
        }

        public IActionResult OnPostRemoveFromCart(string username, string password, string emailAddress, string artworkName)
        {
            // Perform session validation and user authentication
            if (IsUserAuthenticated(username, password, emailAddress))
            {
                // If user is authenticated, remove the item from the cart
                RemoveItemFromCart(artworkName);

                // Redirect back to the cart page
                return RedirectToPage("/Cart");
            }
            else
            {
                // If authentication fails, redirect to sign-in page or display an error message
                return RedirectToPage("/SignIncshtml");
            }
        }

        public IActionResult OnPostSignOut()
        {
            // Clear session data
            HttpContext.Session.Clear();

            // Redirect to the sign-in page
            return RedirectToPage("/Cart");
        }

        private bool IsUserAuthenticated(string username, string password, string emailAddress)
        {

            // Return true if authenticated, false otherwise
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(emailAddress);
        }

        private void RemoveItemFromCart(string artworkName)
        {
            // Retrieve cart items from session

            var cartItems = HttpContext.Session.Get<List<Artwork>>("Cart") ?? new List<Artwork>();

            // Find and remove the item from the cart
            var itemToRemove = cartItems.Find(item => item.ArtworkName == artworkName);
            if (itemToRemove != null)
            {
                cartItems.Remove(itemToRemove);

                // Update cart items in session
                HttpContext.Session.Set("Cart", cartItems);
            }
        }
        //(Khan, 2022):
        public IActionResult OnPostSignIn(string username, string password, string emailAddress)
        {
            // Perform authentication logic here
            bool isAuthenticated = AuthenticateUser(username, password, emailAddress);

            if (isAuthenticated)
            {
                // Clear cart items and old user information from session
                HttpContext.Session.Clear();

                // Set new user information in session
                HttpContext.Session.SetString("Username", username);
                HttpContext.Session.SetString("Password", password);
                HttpContext.Session.SetString("EmailAddress", emailAddress);

                // Redirect to the appropriate page, e.g., home page or dashboard
                return RedirectToPage("/Index");
            }
            else
            {

                // or redirect back to sign-in page with an error message
                return Page();
            }
        }
        private bool AuthenticateUser(string username, string password, string emailAddress)
        {

            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(emailAddress);
        }

        public decimal CalculateTotal()
        {
            return CartItems.Sum(item => item.ArtworkPrice);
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

    public static class SessionExtensions
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, System.Text.Json.JsonSerializer.Serialize(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : System.Text.Json.JsonSerializer.Deserialize<T>(value);
        }
    }
}

//References
//Mrzyglod, K., 2022. Azure for developers. Second ed. Birmingham: Packt.
//Khan, A., 2022. Firebase Authentication with HTML, CSS, JavaScript step-by-step guide.. [Online]
//Available at: https://medium.com/@aishakhan0925/firebase-authentication-with-html-css-javascript-step-by-step-guide-edaa5b0bf04f
//[Accessed 18 May 2024].


