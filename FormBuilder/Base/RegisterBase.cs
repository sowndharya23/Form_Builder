using FormBuilder.Model;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;

namespace FormBuilder.Base
{
    public class RegisterBase : ComponentBase
    {
        public RegisterModel registerModel = new();
        public bool isLoading = false;
        public string errorMessage = string.Empty;
        public string successMessage = string.Empty;
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public IAuthService AuthService { get; set; }
        public bool isPasswordVisible = false;
        public bool isConfirmpasswordVisible = false;
        public string passwordInputType => isPasswordVisible ? "text" : "password";
        public string confirmpasswordInputType => isConfirmpasswordVisible ? "text" : "password";
        protected override void OnInitialized()
        {
            if (AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo("", true);
            }
        }
        public void TogglePasswordVisibility()
        {
            isPasswordVisible = !isPasswordVisible;
        }
        public void ToggleConfirmPasswordVisibility()
        {
            isConfirmpasswordVisible = !isConfirmpasswordVisible;
        }
        public async Task HandleRegister()
        {
            isLoading = true;
            errorMessage = string.Empty;
            successMessage = string.Empty;
            StateHasChanged();

            try
            {
                var result = await AuthService.RegisterAsync(registerModel);
                if (result)
                {
                    successMessage = "Account created successfully! Redirecting to login...";
                    await Task.Delay(2000);
                    Navigation.NavigateTo("");
                }
                else
                {
                    errorMessage = "An account with this email already exists";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred during registration";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }
    }
}
