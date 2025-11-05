using FormBuilder.Model;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace FormBuilder.Service
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterModel model);
        Task<bool> LoginAsync(LoginModel model);
        Task LogoutAsync();
        Task<User?> GetCurrentUserAsync();
        bool IsAuthenticated {  get; }
        event Action? AuthStateChanged;
    }
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        public User? _currentUser;
        public bool IsAuthenticated => _currentUser != null;
        //private static readonly string baseUrl = "https://highqcare.com/formapi/api";
        private static readonly string baseUrl = "https://localhost:7105/api";
        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", "FormBuilder");
            _currentUser = null;
        }
        public event Action? AuthStateChanged;

        private void NotifyAuthStateChanged()
        {
            AuthStateChanged?.Invoke();
        }
        public async Task<User?> GetCurrentUserAsync()
        {
            return await Task.FromResult(_currentUser);
        }

        public async Task<bool> LoginAsync(LoginModel model)
        {
            try
            {
                var request = new
                {
                    Email = model.Email,
                    Password = model.Password,
                    RememberMe = model.RememberMe
                };

                string jsonData = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonConvert.DeserializeObject<AuthResponse>(responseContent);

                    if (authResponse?.Success == true)
                    {
                        _currentUser = authResponse.User;
                        NotifyAuthStateChanged();
                        return true;
                    }
                }
                else
                {
                    // Try to read error message from response
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonConvert.DeserializeObject<AuthResponse>(errorContent);
                    Console.WriteLine($"Login failed: {errorResponse?.Message}");
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                // Call logout API
                await _httpClient.PostAsync($"{baseUrl}/auth/logout", null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logout error: {ex.Message}");
            }
            finally
            {
                _currentUser = null;
                NotifyAuthStateChanged();
            }
        }

        public async Task<bool> RegisterAsync(RegisterModel model)
        {
            try
            {
                var request = new 
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password,
                    ConfirmPassword = model.ConfirmPassword
                };

                string jsonData = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/auth/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonConvert.DeserializeObject<AuthResponse>(responseContent);

                    if (authResponse?.Success == true)
                    {
                        _currentUser = authResponse.User;
                        return true;
                    }
                }
                else
                {
                    // Try to read error message from response
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonConvert.DeserializeObject<AuthResponse>(errorContent);
                    Console.WriteLine($"Registration failed: {errorResponse?.Message}");
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Registration error: {ex.Message}");
                return false;
            }
        }
        public class AuthResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public User User { get; set; } = new User();
        }
    }
}
