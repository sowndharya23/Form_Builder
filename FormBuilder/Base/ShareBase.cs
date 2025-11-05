using FormBuilder.Model;
using FormBuilder.Renderers;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using System.Web;

namespace FormBuilder.Base
{
    public class ShareBase : ComponentBase
    {
        [Parameter]
        public string formId { get; set; }
        public string token { get; set; }

        public FormTemplate form;
        public List<FormControlBase> formControls = new();
        public FormResponse formResponse = new();
        public bool isLoading = true;
        public bool isSubmitting = false;
        public string errorMessage;
        public string successMessage;
        public FormDesignerBase formDesignerBase = new();
        public int parsedFormId;
        public Dictionary<string, string> formData = new();
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public IAuthService AuthService { get; set; }
        protected override void OnInitialized()
        {
            TokenQueryString();
        }
        protected override async Task OnInitializedAsync()
        {
            if (!AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo(""); 
            }
            await LoadForm();
        }
        public void TokenQueryString()
        {
            try
            {
                var uri = new Uri(Navigation.Uri);
                var query = HttpUtility.ParseQueryString(uri.Query);
                token = query["token"];

                if (string.IsNullOrEmpty(token))
                {
                    errorMessage = "Token is missing from the URL.";
                    isLoading = false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error parsing URL: {ex.Message}";
                isLoading = false;
            }
        }
        public async Task LoadForm()
        {
            isLoading = true;
            try
            {
                form = await Helper.GetFormByToken(token);
                if (form != null)
                {
                    if (!int.TryParse(formId, out parsedFormId))
                    {
                        errorMessage = "Form ID mismatch. The share link appears to be invalid.";
                        form = null;
                        return;
                    }
                    if (!string.IsNullOrEmpty(form.FormData))
                    {
                        var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto };
                        formControls = JsonConvert.DeserializeObject<List<FormControlBase>>(form.FormData, settings);
                        formResponse = new FormResponse
                        {
                            Id = parsedFormId
                        };
                        foreach (var control in formControls)
                        {
                            switch (control)
                            {
                                case PhoneControl phone:
                                    formResponse.ResponseData = "";
                                    break;

                                case NameControl name:
                                    if (name.ShowFirstName) formResponse.ResponseData = "";
                                    if (name.ShowMiddleName) formResponse.ResponseData = "";
                                    if (name.ShowLastName) formResponse.ResponseData = "";
                                    break;

                                case AddressControl addr:
                                    if (addr.ShowStreetAddress) formResponse.ResponseData = "";
                                    if (addr.ShowAddressLine2) formResponse.ResponseData = "";
                                    if (addr.ShowCity) formResponse.ResponseData = "";
                                    if (addr.ShowState) formResponse.ResponseData = "";
                                    if (addr.ShowPostalCode) formResponse.ResponseData = "";
                                    if (addr.ShowCountry) formResponse.ResponseData = "";
                                    break;

                                case CheckboxControl checkbox:
                                    foreach (var option in checkbox.Options)
                                        formResponse.ResponseData = "false";
                                    break;

                                case TextControl text:
                                    formResponse.ResponseData = "";
                                    break;

                                case EmailControl email:
                                    formResponse.ResponseData = "";
                                    break;

                                case TextAreaControl textArea:
                                    formResponse.ResponseData = "";
                                    break;

                                case DateControl date:
                                    formResponse.ResponseData = "";
                                    break;

                                case DropdownControl dropdown:
                                    formResponse.ResponseData = "";
                                    break;

                                case RadioControl radio:
                                    formResponse.ResponseData= "";
                                    break;

                                default:
                                    formResponse.ResponseData= "";
                                    break;
                            }
                        }
                    }
                    else
                    {
                        errorMessage = "Form data is empty.";
                    }
                }
                else
                {
                    errorMessage = "Form not found or share link has expired.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error loading form: {ex.Message}";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }



        public async Task HandleSubmit()
        {
            isSubmitting = true;
            successMessage = string.Empty;
            errorMessage = string.Empty;
            await Task.Delay(1);
            await InvokeAsync(StateHasChanged);


            try
            {
                formResponse.FormTemplateId = parsedFormId;
                formResponse.SubmittedAt = DateTime.UtcNow;

                var formattedResponseData = FormatResponseData(formResponse.ResponseData);
                bool success = await Helper.SaveFormResponse(
                    formId: parsedFormId,
                    responseData: formattedResponseData
                );

                if (success)
                {
                    successMessage = "Thank you! Your response has been submitted successfully.";
                }
                else
                {
                    errorMessage = "Sorry, there was an error submitting your response. Please try again.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error submitting form: {ex.Message}";
                Console.WriteLine($"Exception: {ex}");
            }
            finally
            {
                isSubmitting = false;
                StateHasChanged();
            }
        }
        private string FormatResponseData(string responseDataJson)
        {
            if (string.IsNullOrEmpty(responseDataJson))
                return "{}";

            try
            {
                var responseData = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseDataJson);
                if (responseData == null) return "{}";

                var formattedData = new Dictionary<string, string>();
                var checkboxGroups = new Dictionary<string, List<string>>();

                foreach (var kvp in responseData)
                {
                     if (kvp.Key.Contains("_") && (kvp.Value?.ToLower() == "true" || kvp.Value?.ToLower() == "false"))
                    {
                        var baseFieldName = GetBaseFieldName(kvp.Key, responseData.Keys);

                        if (!string.IsNullOrEmpty(baseFieldName))
                        {
                            if (!checkboxGroups.ContainsKey(baseFieldName))
                            {
                                checkboxGroups[baseFieldName] = new List<string>();
                            }

                            if (kvp.Value?.ToLower() == "true")
                            {
                                var optionText = GetOptionText(kvp.Key, baseFieldName);
                                checkboxGroups[baseFieldName].Add(optionText);
                            }
                        }
                        else
                        {
                            formattedData[kvp.Key] = kvp.Value;
                        }
                    }
                    else
                    {
                        formattedData[kvp.Key] = kvp.Value;
                    }
                }

                foreach (var checkboxGroup in checkboxGroups)
                {
                    if (checkboxGroup.Value.Any())
                    {
                        formattedData[checkboxGroup.Key] = JsonConvert.SerializeObject(checkboxGroup.Value);
                    }
                }

                return JsonConvert.SerializeObject(formattedData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting response data: {ex.Message}");
                return responseDataJson;
            }
        }

        private string GetBaseFieldName(string fieldKey, ICollection<string> allKeys)
        {
            var parts = fieldKey.Split('_');
            if (parts.Length < 2) return null;

            for (int i = parts.Length - 1; i > 0; i--)
            {
                var candidate = string.Join("_", parts.Take(i));

                var relatedFields = allKeys.Where(k => k.StartsWith(candidate + "_")).Count();
                if (relatedFields >= 2)
                {
                    return candidate;
                }
            }

            return null;
        }

        private string GetOptionText(string fieldKey, string baseFieldName)
        {
            var optionPart = fieldKey.Substring(baseFieldName.Length + 1); // +1 for the underscore
            return optionPart.Replace('_', ' ');
        }
        private Dictionary<string, string> tempData = new Dictionary<string, string>();

        public string GetValue(string key)
        {
            if (tempData.TryGetValue(key, out var val))
            {
                return val;
            }
            return string.Empty;
        }

        public void SetValue(string key, string value)
        {
            tempData[key] = value ?? string.Empty;
            formResponse.ResponseData = JsonConvert.SerializeObject(tempData);
            StateHasChanged();
        }

        public RenderFragment GetShareControlMarkup(IFormControl control) => builder =>
        {
            RenderingBase rendering = new RenderingBase();
            if (control is not FormControlBase baseControl)
            {
                return;
            }

            string fieldSizeClass = rendering.GetFieldSizeClass(baseControl.FieldSize);
            string inputTextCaseClass = rendering.GetInputTextCaseClass(baseControl.InputTextCase);

            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", $"form-control-container {fieldSizeClass}");

            bool skipOuterLabel = control is NameControl
                    || control is AddressControl;

            if (!skipOuterLabel && !baseControl.HideFieldLabel)
            {
                builder.OpenElement(2, "label");
                builder.AddAttribute(3, "for", baseControl.Id);
                builder.AddContent(4, baseControl.Label);
                builder.CloseElement();
            }

            builder.OpenElement(5, "div");
            builder.AddAttribute(6, "class", "control-content-wrapper");

            switch (baseControl)
            {
                case NameControl nameControl:
                    rendering.RenderNameControl(builder, nameControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case AddressControl addressControl:
                    rendering.RenderAddressControl(builder, addressControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case PhoneControl phoneControl:
                    rendering.RenderPhoneControl(builder, phoneControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case EmailControl emailControl:
                    rendering.RenderEmailControl(builder, emailControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case TextControl:
                case DateControl:
                    rendering.RenderInputControl(builder, baseControl, inputTextCaseClass, fieldSizeClass, GetValue, SetValue);
                    break;

                case TextAreaControl:
                    rendering.RenderTextAreaControl(builder, baseControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case DropdownControl dropdownControl:
                    rendering.RenderDropdownControl(builder, dropdownControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case RadioControl radioControl:
                    rendering.RenderRadioControl(builder, radioControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case CheckboxControl checkboxControl:
                    rendering.RenderCheckboxControl(builder, checkboxControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case ColumnControl columnControl:
                    rendering.RenderColumnControl(
                        builder,
                        columnControl,
                        (colIdx, colCtrl, e) => { }, 
                        GetShareControlMarkup,
                        (ctrl, colIdx, colCtrl) => { },
                        (colCtrl, colIdx, innerIdx, ctrl, e) => { } 
                    );
                    break;

                default:
                    builder.AddContent(145, $"Control type not supported: {baseControl.Type}");
                    break;
            }

            builder.CloseElement();
            builder.CloseElement();
        };
        //private bool ValidateRequiredFields()
        //{
        //    foreach (var control in formControls)
        //    {
        //        if (control.IsRequired)
        //        {
        //            bool isValid = false;

        //            switch (control)
        //            {
        //                case NameControl name:
        //                    // Check all visible name fields
        //                    if (name.ShowFirstName && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{name.Id}_FirstName", "")))
        //                        isValid = true;
        //                    if (name.ShowMiddleName && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{name.Id}_MiddleName", "")))
        //                        isValid = true;
        //                    if (name.ShowLastName && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{name.Id}_LastName", "")))
        //                        isValid = true;
        //                    break;

        //                case AddressControl addr:
        //                    // Check all visible address fields
        //                    if (addr.ShowStreetAddress && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_Street", "")))
        //                        isValid = true;
        //                    if (addr.ShowAddressLine2 && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_Address2", "")))
        //                        isValid = true;
        //                    if (addr.ShowCity && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_City", "")))
        //                        isValid = true;
        //                    if (addr.ShowState && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_State", "")))
        //                        isValid = true;
        //                    if (addr.ShowPostalCode && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_Postal", "")))
        //                        isValid = true;
        //                    if (addr.ShowCountry && !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{addr.Id}_Country", "")))
        //                        isValid = true;
        //                    break;

        //                case PhoneControl phone:
        //                    isValid = !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault($"{phone.Id}_Phone", ""));
        //                    break;

        //                case CheckboxControl checkbox:
        //                    // Check if at least one checkbox is checked
        //                    foreach (var option in checkbox.Options)
        //                    {
        //                        string key = $"{checkbox.Id}_{option.Value}";
        //                        if (formResponse.ResponseData.TryGetValue(key, out string checkboxValue) && checkboxValue == "true")
        //                        {
        //                            isValid = true;
        //                            break;
        //                        }
        //                    }
        //                    break;

        //                case RadioControl radio:
        //                    isValid = !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault(radio.Id.ToString(), ""));
        //                    break;

        //                case DropdownControl dropdown:
        //                    isValid = !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault(dropdown.Id.ToString(), ""));
        //                    break;

        //                default:
        //                    // For simple controls like Text, Email, TextArea
        //                    isValid = !string.IsNullOrWhiteSpace(formResponse.ResponseData.GetValueOrDefault(control.Id.ToString(), ""));
        //                    break;
        //            }

        //            if (!isValid)
        //            {
        //                Console.WriteLine($"Required field validation failed for control: {control.Id} - {control.GetType().Name}");
        //                return false;
        //            }
        //        }
        //    }
        //    return true;
        //}

    }
}
