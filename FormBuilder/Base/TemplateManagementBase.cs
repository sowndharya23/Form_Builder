using FormBuilder.Base;
using FormBuilder.Model;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FormBuilder.Pages
{
    public class TemplateManagementBase : ComponentBase
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager Navigation { get; set; }

        protected List<Template> templates = new List<Template>();
        protected bool isLoading = true;
        protected bool showTemplateModal = false;
        protected bool showDeleteModal = false;
        protected Template editingTemplate = new Template();
        protected Template templateToDelete;
        protected string message = string.Empty;
        protected bool isError = false;
        [Inject]
        public IAuthService AuthService { get; set; }
        protected override async Task OnInitializedAsync()
        {
            if (!AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo("/", true); 
            }
            else
            {
                await LoadTemplates();
            }
                
        }

        protected async Task LoadTemplates()
        {
            isLoading = true;
            StateHasChanged();

            try
            {
                await Task.Delay(300);
                templates = await Helper.GetAllTemplatesAsync();
                templates = templates.Where(t => t.IsDeleted != "D").ToList();
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"Error loading templates: {ex.Message}", true);
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        protected void ShowCreateTemplateModal()
        {
            editingTemplate = new Template
            {
                CreatedDate = DateTime.Now,
                IsDeleted = "A"
            };
            showTemplateModal = true;
            StateHasChanged();
        }

        protected void EditTemplate(Template template)
        {
            editingTemplate = new Template
            {
                Id = template.Id,
                Name = template.Name,
                Description = template.Description,
                Category = template.Category,
                TemplateData = template.TemplateData,
                ModifiedDate = DateTime.Now
            };
            showTemplateModal = true;
            StateHasChanged();
        }

        protected void CloseTemplateModal()
        {
            showTemplateModal = false;
            editingTemplate = new Template();
            StateHasChanged();
        }
   
        protected async Task SaveTemplate()
        {
            if (string.IsNullOrEmpty(editingTemplate.Name))
            {
                await ShowMessageAsync("Template name is required", true);
                return;
            }

            try
            {
                bool success;
                var encodedName = Uri.EscapeDataString(editingTemplate.Name.Trim());
                var encodedDescription = Uri.EscapeDataString(editingTemplate.Description?.Trim() ?? "");
                var encodedCategory = Uri.EscapeDataString(editingTemplate.Category?.Trim() ?? "General");
               

                if (editingTemplate.Id > 0)
                {
                    editingTemplate.ModifiedDate = DateTime.Now;
                    int id = editingTemplate.Id;
                    Navigation.NavigateTo($"formTemplate/{id}");
                  
                }
                else
                {
                    editingTemplate.CreatedDate = DateTime.Now;
                    editingTemplate.IsDeleted = "A";
                    Navigation.NavigateTo($"formTemplate?name={encodedName}&description={encodedDescription}&category={encodedCategory}&fromTemplate=true");
                }

               
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"Error saving template: {ex.Message}", true);
            }
        }
        protected void ViewTemplate(Template template)
        {
            try
            {
                if (!string.IsNullOrEmpty(template.TemplateData))
                {
                    Navigation.NavigateTo($"template/{template.Id}");
                }
                else
                {
                    _ = ShowMessageAsync("This template has no form data", true);
                }
            }
            catch (Exception ex)
            {
                _ = ShowMessageAsync($"Error loading template: {ex.Message}", true);
            }
        }
        protected void LoadTemplate(Template template)
        {
            try
            {
                if (!string.IsNullOrEmpty(template.TemplateData))
                {
                    var encodedName = Uri.EscapeDataString(template.Name);
                    var encodedDescription = Uri.EscapeDataString(template.Description ?? "");
                    var encodedTemplateData = Uri.EscapeDataString(template.TemplateData);

                    Navigation.NavigateTo($"formdesigner?template={encodedTemplateData}&name={encodedName}&description={encodedDescription}&fromTemplate=true");
                }
                else
                {
                    _ = ShowMessageAsync("This template has no form data", true);
                }
            }
            catch (Exception ex)
            {
                _ = ShowMessageAsync($"Error loading template: {ex.Message}", true);
            }
        }

        protected async Task CloneTemplate(Template template)
        {
            try
            {
                var clonedTemplate = new Template
                {
                    Name = $"{template.Name} - Copy",
                    Description = template.Description,
                    Category = template.Category,
                    TemplateData = template.TemplateData,
                    CreatedDate = DateTime.Now,
                    IsDeleted = "A"
                };

                var success = await Helper.SaveTemplateAsync(clonedTemplate);
                if (success)
                {
                    await ShowMessageAsync("Template cloned successfully!");
                    await LoadTemplates();
                }
                else
                {
                    await ShowMessageAsync("Failed to clone template", true);
                }
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"Error cloning template: {ex.Message}", true);
            }
        }

        protected void ShowDeleteConfirmation(Template template)
        {
            templateToDelete = template;
            showDeleteModal = true;
            StateHasChanged();
        }

        protected void CloseDeleteModal()
        {
            showDeleteModal = false;
            templateToDelete = null;
            StateHasChanged();
        }

        protected async Task DeleteTemplate()
        {
            if (templateToDelete == null) return;

            try
            {

                var success = await Helper.DeleteTemplateAsync(templateToDelete.Id);
                if (success)
                {
                    await ShowMessageAsync("Template deleted successfully!");
                    await LoadTemplates();
                    CloseDeleteModal();
                }
                else
                {
                    await ShowMessageAsync("Failed to delete template", true);
                }
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"Error deleting template: {ex.Message}", true);
            }
        }

        protected List<string> ExtractPreviewFields(string templateDataJson)
        {
            var fields = new List<string>();

            if (!string.IsNullOrEmpty(templateDataJson))
            {
                try
                {
                    var formControls = JArray.Parse(templateDataJson);
                    foreach (var control in formControls)
                    {
                        var controlType = control["$type"]?.ToString();
                        var label = control["Label"]?.ToString() ?? "Field";

                        if (controlType?.Contains("NameControl") == true)
                        {
                            if (control["ShowFirstName"]?.Value<bool>() == true)
                                fields.Add(control["FirstNameLabel"]?.ToString() ?? "First Name");
                            if (control["ShowMiddleName"]?.Value<bool>() == true)
                                fields.Add(control["MiddleNameLabel"]?.ToString() ?? "Middle Name");
                            if (control["ShowLastName"]?.Value<bool>() == true)
                                fields.Add(control["LastNameLabel"]?.ToString() ?? "Last Name");
                        }
                        else if (controlType?.Contains("DropdownControl") == true)
                        {
                            var options = control["Options"] as JArray;
                            var optionCount = options?.Count ?? 0;
                            fields.Add($"{label} ({optionCount} options)");
                        }
                        else if (controlType?.Contains("CheckboxControl") == true)
                        {
                            var options = control["Options"] as JArray;
                            var optionCount = options?.Count ?? 0;
                            fields.Add($"{label} ({optionCount} choices)");
                        }
                        else if (controlType?.Contains("RadioControl") == true)
                        {
                            var options = control["Options"] as JArray;
                            var optionCount = options?.Count ?? 0;
                            fields.Add($"{label} ({optionCount} options)");
                        }
                        else if (controlType?.Contains("AddressControl") == true)
                        {
                            fields.Add("Address Fields");
                        }
                        else if (!string.IsNullOrEmpty(controlType))
                        {
                            if (!string.IsNullOrEmpty(label))
                                fields.Add(label);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error extracting preview fields: {ex.Message}");
                }
            }

            return fields.Distinct().ToList();
        }

        protected async Task ShowMessageAsync(string msg, bool error = false)
        {
            message = msg;
            isError = error;
            StateHasChanged();
            _ = ClearMessageAfterDelayAsync(5000);
        }

        private async Task ClearMessageAfterDelayAsync(int milliseconds)
        {
            await Task.Delay(milliseconds);
            await InvokeAsync(() =>
            {
                ClearMessage();
                StateHasChanged();
            });
        }

        protected void ClearMessage()
        {
            message = string.Empty;
            isError = false;
        }

        protected async Task CreateSampleTemplates()
        {
            try
            {
                isLoading = true;
                StateHasChanged();

                var sampleTemplates = new[]
                {
                    new Template
                    {
                        Name = "Contact Form Template",
                        Description = "Basic contact information form with name, email, phone, and message",
                        Category = "Contact",
                        TemplateData = GetSampleContactFormData(),
                        CreatedDate = DateTime.Now,
                        IsDeleted = "A"
                    },
                    new Template
                    {
                        Name = "User Registration Template",
                        Description = "Complete user registration form with personal details",
                        Category = "Registration",
                        TemplateData = GetSampleRegistrationFormData(),
                        CreatedDate = DateTime.Now,
                        IsDeleted = "A"
                    },
                    new Template
                    {
                        Name = "Feedback Form Template",
                        Description = "Customer feedback form with ratings and comments",
                        Category = "Feedback",
                        TemplateData = GetSampleFeedbackFormData(),
                        CreatedDate = DateTime.Now,
                        IsDeleted = "A"
                    },
                    new Template
                    {
                        Name = "Job Application Template",
                        Description = "Comprehensive job application form",
                        Category = "Application",
                        TemplateData = GetSampleJobApplicationFormData(),
                        CreatedDate = DateTime.Now,
                        IsDeleted = "A"
                    },
                    new Template
                    {
                        Name = "Customer Survey Template",
                        Description = "Product satisfaction survey with multiple question types",
                        Category = "Survey",
                        TemplateData = GetSampleSurveyFormData(),
                        CreatedDate = DateTime.Now,
                        IsDeleted = "A"
                    }
                };

                int createdCount = 0;
                foreach (var template in sampleTemplates)
                {
                    var success = await Helper.SaveTemplateAsync(template);
                    if (success)
                        createdCount++;
                    await Task.Delay(100);
                }

                await LoadTemplates();
                await ShowMessageAsync($"{createdCount} sample templates created successfully!");
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"Error creating sample templates: {ex.Message}", true);
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        private string GetSampleContactFormData()
        {
            var controls = new List<FormControlBase>
            {
                new NameControl {
                    Label = "Contact Information",
                    ShowFirstName = true,
                    ShowLastName = true,
                    FirstNameLabel = "First Name",
                    LastNameLabel = "Last Name",
                    FirstNamePlaceholder = "Enter your first name",
                    LastNamePlaceholder = "Enter your last name"
                },
                new EmailControl {
                    Label = "Email Address",
                    PlaceholderText = "your.email@example.com",
                    FieldSize = FieldSize.Medium
                },
                new PhoneControl {
                    Label = "Phone Number",
                    PlaceholderText = "(555) 123-4567",
                    FieldSize = FieldSize.Medium
                },
                new DropdownControl {
                    Label = "Contact Reason",
                    Options = new List<string> { "General Inquiry", "Support", "Sales", "Feedback", "Other" },
                    FieldSize = FieldSize.Medium
                },
                new TextAreaControl {
                    Label = "Message",
                    PlaceholderText = "Please enter your message here...",
                    FieldSize = FieldSize.Large
                }
            };

            return JsonConvert.SerializeObject(controls, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
        }

        private string GetSampleRegistrationFormData()
        {
            var controls = new List<FormControlBase>
            {
                new NameControl {
                    Label = "Personal Information",
                    ShowFirstName = true,
                    ShowLastName = true,
                    FirstNameLabel = "First Name",
                    LastNameLabel = "Last Name",
                    FirstNamePlaceholder = "Enter first name",
                    LastNamePlaceholder = "Enter last name"
                },
                new EmailControl {
                    Label = "Email Address",
                    PlaceholderText = "your.email@example.com"
                },
                new PhoneControl {
                    Label = "Phone Number",
                    PlaceholderText = "(555) 123-4567"
                },
                new DateControl {
                    Label = "Date of Birth",
                    PlaceholderText = "MM/DD/YYYY"
                },
                new DropdownControl {
                    Label = "Gender",
                    Options = new List<string> { "Male", "Female", "Other", "Prefer not to say" }
                },
                new AddressControl {
                    Label = "Home Address",
                    ShowStreetAddress = true,
                    ShowCity = true,
                    ShowState = true,
                    ShowPostalCode = true,
                    StreetAddressLabel = "Street Address",
                    CityLabel = "City",
                    StateLabel = "State",
                    PostalCodeLabel = "ZIP Code"
                }
            };
            return JsonConvert.SerializeObject(controls, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
        }

        private string GetSampleFeedbackFormData()
        {
            var controls = new List<FormControlBase>
            {
                new NameControl {
                    Label = "Your Information",
                    ShowFirstName = true,
                    ShowLastName = true,
                    FirstNameLabel = "First Name",
                    LastNameLabel = "Last Name"
                },
                new EmailControl {
                    Label = "Email Address",
                    PlaceholderText = "your.email@example.com"
                },
                new RadioControl {
                    Label = "Overall Satisfaction",
                    Options = new List<string> { "Very Satisfied", "Satisfied", "Neutral", "Unsatisfied", "Very Unsatisfied" }
                },
                new DropdownControl {
                    Label = "How did you hear about us?",
                    Options = new List<string> { "Google Search", "Social Media", "Friend Referral", "Advertisement", "Other" }
                },
                 new CheckboxControl {
            Label = "What features do you like?",
            Options = new List<CheckboxOption>
            {
                new CheckboxOption { Value = "User Interface", IsVisible = true },
                new CheckboxOption { Value = "Performance", IsVisible = true },
                new CheckboxOption { Value = "Customer Support", IsVisible = true },
                new CheckboxOption { Value = "Price", IsVisible = true }
            }
        },
                new TextAreaControl {
                    Label = "Additional Comments",
                    PlaceholderText = "Please share any additional feedback...",
                    FieldSize = FieldSize.Large
                }
            };

            return JsonConvert.SerializeObject(controls, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
        }

        private string GetSampleJobApplicationFormData()
        {
            var controls = new List<FormControlBase>
            {
                new NameControl {
                    Label = "Applicant Information",
                    ShowFirstName = true,
                    ShowMiddleName = true,
                    ShowLastName = true,
                    FirstNameLabel = "First Name",
                    MiddleNameLabel = "Middle Name",
                    LastNameLabel = "Last Name"
                },
                new EmailControl { Label = "Email Address" },
                new PhoneControl { Label = "Phone Number" },
                new AddressControl {
                    Label = "Current Address",
                    ShowStreetAddress = true,
                    ShowAddressLine2 = true,
                    ShowCity = true,
                    ShowState = true,
                    ShowPostalCode = true,
                    ShowCountry = true
                },
                new DateControl { Label = "Available Start Date" },
                new DropdownControl {
                    Label = "Position Applied For",
                    Options = new List<string> { "Software Developer", "Project Manager", "UX Designer", "Data Analyst", "Marketing Specialist" }
                },
                new RadioControl {
                    Label = "Employment Type",
                    Options = new List<string> { "Full-time", "Part-time", "Contract", "Internship" }
                },
                new TextAreaControl {
                    Label = "Cover Letter",
                    PlaceholderText = "Tell us why you're interested in this position...",
                    FieldSize = FieldSize.Large
                }
            };

            return JsonConvert.SerializeObject(controls, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
        }

        private string GetSampleSurveyFormData()
        {
            var controls = new List<FormControlBase>
            {
                new TextControl {
                    Label = "Survey Title",
                    PlaceholderText = "Enter survey title"
                },
                new RadioControl {
                    Label = "How often do you use our product?",
                    Options = new List<string> { "Daily", "Weekly", "Monthly", "Rarely", "First Time" }
                },
                new CheckboxControl {
                    Label = "Which platforms do you use?",
                    Options = new List<CheckboxOption>
                    {
                        new CheckboxOption { Value = "Web Browser", IsVisible = true },
                        new CheckboxOption { Value = "Mobile App", IsVisible = true },
                        new CheckboxOption { Value = "Desktop App", IsVisible = true },
                        new CheckboxOption { Value = "Tablet", IsVisible = true }
                    }
                },
                new DropdownControl {
                    Label = "How would you rate our customer service?",
                    Options = new List<string> { "Excellent", "Good", "Average", "Poor", "Very Poor" }
                },
                new RadioControl {
                    Label = "How likely are you to recommend us?",
                    Options = new List<string> { "Very Likely", "Likely", "Neutral", "Unlikely", "Very Unlikely" }
                },
                new TextAreaControl {
                    Label = "Suggestions for Improvement",
                    PlaceholderText = "What can we do better?",
                    FieldSize = FieldSize.Large
                },
                  new CheckboxControl {
            Label = "Would you like to participate in future research?",
            Options = new List<CheckboxOption>
            {
                new CheckboxOption { Value = "Yes, I'd like to participate", IsVisible = true }
            }
        }
    };

            return JsonConvert.SerializeObject(controls, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
        }
    }
}