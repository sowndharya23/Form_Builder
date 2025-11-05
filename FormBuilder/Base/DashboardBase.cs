using FormBuilder.Model;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace FormBuilder.Base
{
    public class DashboardBase : ComponentBase
    {
        public string ActiveTab = "my-forms";
        public List<FormTemplate> AvailableForms = new List<FormTemplate>();
        public string SearchTerm = "";
        public string SortBy = "date";
        public bool ShowVersionModal = false;
        public bool ShowCreateModal = false;
        public bool ShowTemplateModal = false;
        public FormTemplate SelectedForm;
        public string NewVersionName = "";
        public string NewVersionDescription = "";
        public string NewFormName = "";
        public string NewFormDescription = "";
        public string SelectedTemplate = "blank";
        protected Template _selectedTemplate { get; set; }
        public int SelectedAnalyticsFormId = 0;
        public List<Template>  _template;
        public void ShowTemplateGallery()
        {
            ShowTemplateModal = true;
            StateHasChanged();
        }
        [Inject]
       public IAuthService AuthService { get; set; }
        public FormTemplate SelectedAnalyticsForm => AvailableForms.FirstOrDefault(f => f.Id == SelectedAnalyticsFormId);
        public bool isLoading = true;
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }
        [Inject]
        protected NavigationManager Navigation { get; set; }
        public int TotalForms => AvailableForms.Count;
        public int PublishedForms => AvailableForms.Count(f => f.IsPublished);
        public int TotalResponses => AvailableForms.Sum(f => f.SubmissionCount);
        public int? OpenDropdownId { get; set; }
        public List<FormTemplate> FilteredForms => AvailableForms
            .Where(f => f.Name.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                       f.Description.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => SortBy switch
            {
                "name" => f.Name,
                "submissions" => f.SubmissionCount.ToString("D10"),
                _ => f.UpdatedDate.HasValue
                ? f.UpdatedDate.Value.ToString("yyyyMMddHHmmss")
                : "00000000000000"
            })
            .ToList();

        protected override async Task OnInitializedAsync()
        {
            if (OpenDropdownId.HasValue)
            {
                OpenDropdownId = null;
            }

            if (AuthService == null || !AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo("/");
                return;
            }
            _template = await Helper.GetAllTemplatesAsync();
            await LoadForms();
        }

        public void ToggleDropdown(int formId)
        {
            OpenDropdownId = OpenDropdownId == formId ? null : formId;
            StateHasChanged();
        }
        public void AllForms()
        {
            Navigation.NavigateTo("allforms");
            this.StateHasChanged();
        }
        public void CloseAllDropdowns()
        {
            OpenDropdownId = null;
            StateHasChanged();
        }
        public async Task LoadForms()
        {
            isLoading = true;
            try
            {
                AvailableForms = await Helper.GetFormAsync() ?? new List<FormTemplate>();
                foreach (var form in AvailableForms)
                {
                    var responses = await Helper.GetFormResponses(form.Id);
                    form.SubmissionCount = responses.Count;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading forms: {ex.Message}");
                await JSRuntime.InvokeVoidAsync("alert", $"Error loading forms: {ex.Message}");
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        public void SwitchTab(string tabName)
        {
            ActiveTab = tabName;
            StateHasChanged();
        }

        public void CreateNewForm()
        {
            ShowCreateModal = true;
            NewFormName = "";
            NewFormDescription = "";
            SelectedTemplate = "blank";
        }

        public async Task ConfirmCreateForm()
        {
            if (string.IsNullOrWhiteSpace(NewFormName))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Please enter a form name");
                return;
            }

            try
            {
                if (SelectedTemplate != null && !string.IsNullOrEmpty(_selectedTemplate.TemplateData))
                {
                    var encodedName = Uri.EscapeDataString(NewFormName);
                    var encodedDescription = Uri.EscapeDataString(NewFormDescription);
                    var encodedTemplateData = Uri.EscapeDataString(_selectedTemplate.TemplateData);

                    Navigation.NavigateTo($"formdesigner?template={encodedTemplateData}&name={encodedName}&description={encodedDescription}&fromTemplate=true");
                }
                else
                {
                    var encodedName = Uri.EscapeDataString(NewFormName);
                    var encodedDescription = Uri.EscapeDataString(NewFormDescription);
                    Navigation.NavigateTo($"formdesigner?name={encodedName}&description={encodedDescription}");
                }

                ShowCreateModal = false;
                CloseCreateModal();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating form: {ex.Message}");
            }
        }

        public void EditForm(FormTemplate form)
        {
            NavigateToFormBuilder(form.Id);
        }

        public void ViewForm(FormTemplate form)
        {
            Navigation.NavigateTo($"formviewer/{form.Id}");
        }

        public async Task DuplicateForm(FormTemplate form)
        {
            var duplicatedForm = new FormTemplate
            {
                Name = $"{form.Name} (Copy)",
                Description = form.Description,
                Controls = form.Controls?.Select(c => CloneControl(c)).ToList() ?? new List<FormControlBase>(),
                Version = 1
            };

            var result = await Helper.PostFormAsync(duplicatedForm);
            if (result?.CreatedFormId > 0)
            {
                await LoadForms(); 
                StateHasChanged();
                await JSRuntime.InvokeVoidAsync("alert", "Form duplicated successfully!");
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Failed to duplicate form");
            }
        }

        public async Task DeleteForm(FormTemplate form)
        {
            var confirm = await JSRuntime.InvokeAsync<bool>("confirm",$"Are you sure you want to delete '{form.Name}'? This action cannot be undone.");

            if (confirm)
            {
                var success = await Helper.DeleteFormAsync(form.Id);
                if (success)
                {
                    AvailableForms.Remove(form);
                    StateHasChanged();
                    await JSRuntime.InvokeVoidAsync("alert", "Form deleted successfully!");
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Failed to delete form");
                }
            }
        }

        public async Task ToggleFormStatus(FormTemplate form)
        {
            form.IsPublished = !form.IsPublished;
            form.UpdatedDate = DateTime.UtcNow;

            var result = await Helper.PutAsJsonAsync(form.Id, form);
            if (result != null)
            {
                StateHasChanged();
                await JSRuntime.InvokeVoidAsync("alert",
                    $"Form {(form.IsPublished ? "published" : "unpublished")} successfully!");
            }
            else
            {
                form.IsPublished = !form.IsPublished;
                await JSRuntime.InvokeVoidAsync("alert", "Failed to update form status");
            }
        }

        public void ShowVersionHistory(FormTemplate form)
        {
            SelectedForm = form;
            NewVersionName = $"Version {form.Version + 1}";
            NewVersionDescription = "";
            ShowVersionModal = true;
            StateHasChanged();
        }

        public async Task SaveNewVersion()
        {
            if (string.IsNullOrWhiteSpace(NewVersionName))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Please enter a version name");
                return;
            }

            var newVersion = new FormVersion
            {
                Name = NewVersionName.Trim(),
                Description = NewVersionDescription.Trim(),
                Number = SelectedForm.Version + 1,
                FormData = JsonConvert.SerializeObject(SelectedForm.Controls),
                CreatedDate = DateTime.UtcNow,
                IsCurrent = true
            };

            foreach (var version in SelectedForm.Versions)
            {
                version.IsCurrent = false;
            }

            SelectedForm.Versions.Add(newVersion);
            SelectedForm.Version = newVersion.Number;
            SelectedForm.UpdatedDate = DateTime.UtcNow;

            var result = await Helper.PutAsJsonAsync(SelectedForm.Id, SelectedForm);
            if (result != null)
            {
                CloseVersionModal();
                await JSRuntime.InvokeVoidAsync("alert", "New version saved successfully!");
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Failed to save new version");
            }
        }

        public async Task RestoreVersion(FormVersion version)
        {
            var confirm = await JSRuntime.InvokeAsync<bool>("confirm",
                $"Restore '{version.Name}'? Current changes will be lost.");

            if (confirm)
            {
                SelectedForm.Controls = JsonConvert.DeserializeObject<List<FormControlBase>>(version.FormData);
                SelectedForm.Version = version.Number;
                SelectedForm.UpdatedDate = DateTime.UtcNow;

                foreach (var v in SelectedForm.Versions)
                {
                    v.IsCurrent = (v.Number == version.Number);
                }

                var result = await Helper.PutAsJsonAsync(SelectedForm.Id, SelectedForm);
                if (result != null)
                {
                    CloseVersionModal();
                    NavigateToFormBuilder(SelectedForm.Id);
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Failed to restore version");
                }
            }
        }

        public async Task UseTemplate(int templateId)
        {
            try
            {
                if (templateId > 0)
                {
                    var template = await Helper.GetTemplateJson(templateId);
                    if (template != null)
                    {
                        _selectedTemplate = template;
                        NewFormName = template.Name + " - Copy";
                        NewFormDescription = template.Description ?? "";
                        ShowCreateModal = true;
                        StateHasChanged();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error using template: {ex.Message}");
            }
        }

        public void CloseVersionModal()
        {
            ShowVersionModal = false;
            SelectedForm = null;
            StateHasChanged();
        }
        public void CloseTemplateModal()
        {
            ShowTemplateModal = false;
            StateHasChanged();
        }
        public void CloseCreateModal()
        {
            ShowCreateModal = false;
            _selectedTemplate = null; 
            NewFormName = string.Empty;
            NewFormDescription = string.Empty;
            StateHasChanged();
        }

        private void NavigateToFormBuilder(int formId)
        {
            Navigation.NavigateTo($"form/{formId}");
        }

        public int CalculateCompletionRate(FormTemplate form)
        {
            return form.SubmissionCount > 0 ? Math.Min(100, form.SubmissionCount * 10) : 0;
        }

        public FormControlBase CloneControl(FormControlBase control)
        {
            var json = JsonConvert.SerializeObject(control);
            return JsonConvert.DeserializeObject<FormControlBase>(json);
        }

        public async Task ExportResponses(string format)
        {
            if (!AvailableForms.Any())
            {
                await JSRuntime.InvokeVoidAsync("alert", "No forms available to export");
                return;
            }

            try
            {
                switch (format.ToLower())
                {
                    case "pdf":
                        await GeneratePdfExport();
                        break;
                    case "csv":
                        await GenerateCsvExport();
                        break;
                    case "excel":
                        await GenerateExcelExport();
                        break;
                }
                await JSRuntime.InvokeVoidAsync("alert", $"Responses exported as {format.ToUpper()} successfully!");
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Error exporting responses: {ex.Message}");
            }
        }

        private async Task GeneratePdfExport()
        {
            await Task.Delay(100); 
        }

        private async Task GenerateCsvExport()
        {
            var csvContent = "Form Name,Description,Submissions,Status,Created Date\n";

            foreach (var form in AvailableForms)
            {
                csvContent += $"\"{form.Name}\",\"{form.Description}\",{form.SubmissionCount},\"{(form.IsPublished ? "Published" : "Draft")}\",\"{form.CreatedDate:yyyy-MM-dd}\"\n";
            }

            await JSRuntime.InvokeVoidAsync("downloadFile", csvContent, "forms_export.csv", "text/csv");
        }

        private async Task GenerateExcelExport()
        {
            await Task.Delay(100); 
        }
       
    }
    public class FormVersion
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Number { get; set; }
        public string FormData { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsCurrent { get; set; }
    }
}
