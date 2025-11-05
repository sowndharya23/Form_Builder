using FormBuilder.Model;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;

namespace FormBuilder.Base
{
    public class LoginBase : ComponentBase
    {
        public LoginModel loginModel = new();
        public bool isLoading = false;
        public string errorMessage = string.Empty;
        [Inject]
        public NavigationManager Navigation {  get; set; }
        [Inject]
        public IAuthService AuthService {  get; set; }
        public bool isPasswordVisible = false;
        public string passwordInputType => isPasswordVisible ? "text" : "password";
        public bool isInitialized = false;
        protected override void OnInitialized()
        {
            if (AuthService?.IsAuthenticated == true)
            {
                Navigation.NavigateTo("");
            }
            isInitialized = true;
        }
      

        public void TogglePasswordVisibility()
        {
            isPasswordVisible = !isPasswordVisible;
        }

        public async Task HandleLogin()
        {
            try
            {
                isLoading = true;
                var success = await AuthService.LoginAsync(loginModel);
                isLoading = false;

                if (success)
                {
                    Navigation.NavigateTo("dashboard", false);
                }
                else
                {
                    errorMessage = "Invalid email or password";

                }
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred during login";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }
    }
}
