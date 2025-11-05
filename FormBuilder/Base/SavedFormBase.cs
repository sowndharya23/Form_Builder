using FormBuilder.Model;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FormBuilder.Base
{
    public class SavedFormBase:ComponentBase
    {
        public DashboardBase dashboardBase = new();
        public bool _isLoading = true;
        public int _formIdToDelete;
        public FormTemplate _currentShareForm;
        public string _shareUrl;
        public bool AllowMultipleResponses = true;
        public DateTime? ShareExpiry;
        [Inject]
        public IJSRuntime JSRuntime { get; set; }
        [Inject]
        public NavigationManager Navigation {get; set; }
        [Inject]
        public IAuthService AuthService { get; set; }
        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                JSRuntime.InvokeVoidAsync("initDropdownClose");
            }
        }
        protected override async Task OnInitializedAsync()
        {
            try
            {
                if (!AuthService.IsAuthenticated)
                {
                    Navigation.NavigateTo(""); // redirect to login
                }

                dashboardBase.AvailableForms = await Helper.GetFormAsync();
                foreach (var form in dashboardBase.AvailableForms)
                {
                    var response = await Helper.GetFormResponses(form.Id);
                    form.SubmissionCount = response.Count;
                }
               
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading forms: {ex.Message}");
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }

        public void ToggleDropdown(int formId)
        {
            dashboardBase.OpenDropdownId = dashboardBase.OpenDropdownId == formId ? null : formId;
            StateHasChanged();
        }

        public async Task DeleteForm()
        {
            try
            {
                var success = await Helper.DeleteFormAsync(_formIdToDelete);

                if (success)
                {
                    dashboardBase.AvailableForms = await Helper.GetFormAsync();
                    await CloseAlert();
                    StateHasChanged();
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "alertmsg", "Failed to delete form. Please try again.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting form: {ex.Message}");
                await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "alertmsg", "An error occurred while deleting the form.");
            }
        }
        public void ViewResponses(FormTemplate form)
        {
            dashboardBase.OpenDropdownId = null;
            Navigation.NavigateTo($"form/{form.Id}/responses");
        }
        public async Task ShareForm(FormTemplate form)
        {
            _currentShareForm = form;
            _shareUrl = null;
            AllowMultipleResponses = true;
            ShareExpiry = null;
            if (!string.IsNullOrEmpty(form.ShareToken))
            {
                _shareUrl = $"{Navigation.BaseUri}share/{form.Id}?token={form.ShareToken}";
                AllowMultipleResponses = form.AllowMultipleResponses;
                ShareExpiry = form.ShareExpiry;
            }

            dashboardBase.OpenDropdownId = null;
            await JSRuntime.InvokeVoidAsync("OpenAlertModal", "shareModal", "shareModalLabel", "");
            StateHasChanged();
        }
       

        public void CreateNewForm()
        {
            dashboardBase.NewFormName = "";
            dashboardBase.NewFormDescription = "";
            dashboardBase.SelectedTemplate = "blank";
            dashboardBase.ShowCreateModal = true;
            Navigation.NavigateTo("formdesigner");
        }

        public void EditForm(FormTemplate form)
        {
            Navigation.NavigateTo($"Form/{form.Id}");
        }

        public void ViewForm(FormTemplate form)
        {
            Navigation.NavigateTo($"formviewer/{form.Id}");
        }

        public async Task CloseAlert()
        {
            await JSRuntime.InvokeVoidAsync("CloseAlert", "savealert");
        }

        public void DuplicateForm(FormTemplate form)
        {
            dashboardBase.DuplicateForm(form);
            dashboardBase.OpenDropdownId = null; 
            StateHasChanged();
        }
        public async Task OpenDeleteModal(int formId)
        {
            _formIdToDelete = formId;
            await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "alertmsg", "Are you sure you want to delete this form? This action cannot be undone.");
        }
        public void ShowVersionHistory(FormTemplate form)
        {
            dashboardBase.ShowVersionHistory(form);
            dashboardBase.OpenDropdownId = null; 
            StateHasChanged();
        }
        public async Task GenerateShareLink()
        {
            if (_currentShareForm == null) return;
              
            try
            {
                var token = await Helper.GenerateShareLink(_currentShareForm.Id, ShareExpiry, AllowMultipleResponses);
                if (!string.IsNullOrEmpty(token))
                {
                    _shareUrl = $"{Navigation.BaseUri}share/{_currentShareForm.Id}?token={token}";
                    dashboardBase.AvailableForms = await Helper.GetFormAsync();
                    StateHasChanged();

                    await JSRuntime.InvokeVoidAsync("alert", "Share link generated successfully!");
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Error generating share link: {ex.Message}");
            }
        }

        public async Task RevokeShareLink()
        {
            if (_currentShareForm == null) return;

            try
            {
                var success = await Helper.RevokeShareLink(_currentShareForm.Id);
                if (success)
                {
                    _shareUrl = null;
                    dashboardBase.AvailableForms = await Helper.GetFormAsync();
                    StateHasChanged();
                    await JSRuntime.InvokeVoidAsync("alert", "Share link revoked successfully!");
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Error revoking share link: {ex.Message}");
            }
        }

        public async Task CloseShareModal()
        {
            await JSRuntime.InvokeVoidAsync("CloseAlert", "shareModal");
            _currentShareForm = null;
            _shareUrl = null;
            StateHasChanged();
        }
    }
}
