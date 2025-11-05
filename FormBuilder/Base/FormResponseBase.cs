using FormBuilder.Model;
using FormBuilder.Pages;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace FormBuilder.Base
{
    public class FormResponseBase : ComponentBase
    {
        [Parameter]
        public string FormId { get; set; }
        protected FormTemplate form;
        protected List<FormResponse> responses = new List<FormResponse>();
        protected bool isLoading = true;
        protected List<FormField> formFields = new List<FormField>();
        public bool showShareModal = false;
        public string shareUrl;
        public bool allowMultipleResponses = true;
        public DateTime? shareExpiry;
        [Inject]
        protected NavigationManager Navigation { get; set; }
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }
        [Inject]
        public IAuthService AuthService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            if (!AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo(""); // redirect to login
            }
                await LoadFormAndResponses();
        }

        protected async Task LoadFormAndResponses()
        {
            isLoading = true;
            StateHasChanged();

            try
            {
                if (int.TryParse(FormId, out int formId))
                {
                    form = await Helper.GetFormById(formId);

                    if (form != null)
                    {
                        responses = await Helper.GetFormResponses(formId);

                        // Extract field structure from form template JSON
                        formFields = ExtractFormFieldsFromJson(form.FormData);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading responses: {ex.Message}");
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        protected List<FormField> GetFormFields()
        {
            return formFields;
        }
        public Dictionary<string, string> GetResponseData(FormResponse response)
        {
            if (string.IsNullOrEmpty(response.ResponseData))
                return new Dictionary<string, string>();

            try
            {
                string jsonData = response.ResponseData.Trim();

                if (jsonData.StartsWith("\"") && jsonData.EndsWith("\""))
                {
                    jsonData = jsonData.Substring(1, jsonData.Length - 2);
                }

                // First, fix the basic double encoding
                jsonData = jsonData.Replace("\\\"", "\"")
                                  .Replace("\\\\", "\\");

                // Now handle the stringified arrays specifically
                jsonData = FixStringifiedArrays(jsonData);

                // Deserialize as object first to handle mixed types
                var objectDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonData)
                                ?? new Dictionary<string, object>();

                // Convert all values to strings
                var stringDict = new Dictionary<string, string>();
                foreach (var kvp in objectDict)
                {
                    if (kvp.Value is JArray array)
                    {
                        // Convert array to comma-separated string
                        stringDict[kvp.Key] = string.Join(",", array.Select(x => x.ToString()));
                    }
                    else
                    {
                        stringDict[kvp.Key] = kvp.Value?.ToString() ?? string.Empty;
                    }
                }

                return stringDict;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deserializing response data: {ex.Message}");
                Console.WriteLine($"Raw data: {response.ResponseData}");
                return new Dictionary<string, string>();
            }
        }

        private string FixStringifiedArrays(string jsonData)
        {
            
            return Regex.Replace(jsonData, @"""(\s*\[\\"".*?\\""\]\s*)""", match =>
            {
                var stringifiedArray = match.Groups[1].Value;
                var cleanedArray = stringifiedArray.Replace("\\\"", "\"");
                return cleanedArray;
            }, RegexOptions.Singleline);
        }


       
        private List<FormField> ExtractFormFieldsFromJson(string formDataJson)
        {
            var fields = new List<FormField>();

            if (!string.IsNullOrEmpty(formDataJson))
            {
                try
                {
                    // Parse the JSON array
                    var formControls = JArray.Parse(formDataJson);

                    foreach (var control in formControls)
                    {
                        var controlType = control["$type"]?.ToString();
                        var label = control["Label"]?.ToString() ?? "Field";
                        var id = control["Id"]?.ToString() ?? "0";

                        // Extract fields based on control type
                        switch (controlType)
                        {
                            case string type when type.Contains("NameControl"):
                                if (control["ShowFirstName"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "FirstName",
                                        Label = control["FirstNameLabel"]?.ToString() ?? "First Name",
                                        FieldType = "text"
                                    });
                                if (control["ShowMiddleName"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "MiddleName",
                                        Label = control["MiddleNameLabel"]?.ToString() ?? "Middle Name",
                                        FieldType = "text"
                                    });
                                if (control["ShowLastName"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "LastName",
                                        Label = control["LastNameLabel"]?.ToString() ?? "Last Name",
                                        FieldType = "text"
                                    });
                                break;

                            case string type when type.Contains("PhoneControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "text"
                                });
                                break;

                            case string type when type.Contains("EmailControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "text"
                                });
                                break;

                            case string type when type.Contains("TextControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "text"
                                });
                                break;

                            case string type when type.Contains("TextAreaControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "text"
                                });
                                break;

                            case string type when type.Contains("DateControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "date"
                                });
                                break;

                            case string type when type.Contains("DropdownControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "dropdown"
                                });
                                break;

                            case string type when type.Contains("RadioControl"):
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "radio"
                                });
                                break;

                            case string type when type.Contains("CheckboxControl"):
                                // For checkboxes, create a single field that will handle multiple options
                                var options = control["Options"] as JArray;
                                var checkboxField = new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "checkbox",
                                    Options = new List<string>()
                                };

                                if (options != null)
                                {
                                    foreach (var option in options)
                                    {
                                        var optionValue = option["Value"]?.ToString() ?? "Option";
                                        checkboxField.Options.Add(optionValue);
                                    }
                                }
                                fields.Add(checkboxField);
                                break;

                            case string type when type.Contains("AddressControl"):
                                if (control["ShowStreetAddress"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "StreetAddress",
                                        Label = control["StreetAddressLabel"]?.ToString() ?? "Street Address",
                                        FieldType = "text"
                                    });
                                if (control["ShowAddressLine2"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "AddressLine2",
                                        Label = control["AddressLine2Label"]?.ToString() ?? "Address Line 2",
                                        FieldType = "text"
                                    });
                                if (control["ShowCity"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "City",
                                        Label = control["CityLabel"]?.ToString() ?? "City",
                                        FieldType = "text"
                                    });
                                if (control["ShowState"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "State",
                                        Label = control["StateLabel"]?.ToString() ?? "State",
                                        FieldType = "text"
                                    });
                                if (control["ShowPostalCode"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "PostalCode",
                                        Label = control["PostalCodeLabel"]?.ToString() ?? "Postal Code",
                                        FieldType = "text"
                                    });
                                if (control["ShowCountry"]?.Value<bool>() == true)
                                    fields.Add(new FormField
                                    {
                                        Key = "Country",
                                        Label = control["CountryLabel"]?.ToString() ?? "Country",
                                        FieldType = "text"
                                    });
                                break;

                            default:
                                fields.Add(new FormField
                                {
                                    Key = label,
                                    Label = label,
                                    FieldType = "text"
                                });
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error extracting form fields from JSON: {ex.Message}");
                    Console.WriteLine($"JSON Data: {formDataJson}");
                }
            }

            return fields;
        }
        public string FormatCheckboxResponse(string responseValue, List<string> options)
        {
            if (string.IsNullOrEmpty(responseValue))
                return "<span class='text-muted'>-</span>";

            try
            {
                List<string> selectedOptions;

                
                    selectedOptions = responseValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                  .Select(s => s.Trim())
                                                  .ToList();
                

                if (selectedOptions == null || !selectedOptions.Any())
                    return "<span class='text-muted'>-</span>";
                var checkmark = "<span class='checked-option'>✓</span>";
                var formattedOptions = selectedOptions.Select(option =>
                    $"{checkmark} {option}");
                return string.Join("&nbsp;&nbsp;&nbsp;", formattedOptions);
            }
            catch
            {
                // Final fallback
                return $"<span class='text-muted'>{responseValue}</span>";
            }
        }
        protected void GoBack()
        {
            Navigation.NavigateTo("allforms");
        }

        public void ShareForm()
        {
            showShareModal = true;
            shareUrl = null;
            allowMultipleResponses = true;
            shareExpiry = null;

            // If form is already shared, show the existing share link
            if (!string.IsNullOrEmpty(form?.ShareToken))
            {
                shareUrl = $"{Navigation.BaseUri}share/{form.Id}?token={form.ShareToken}";
                allowMultipleResponses = form.AllowMultipleResponses;
                shareExpiry = form.ShareExpiry;
            }

            // Show the modal using JavaScript
            _ = JSRuntime.InvokeVoidAsync("OpenAlertModal", "shareModal", "shareModalLabel", "");
            StateHasChanged();
        }

        public async Task GenerateShareLink()
        {
            if (form == null) return;

            try
            {
                var token = await Helper.GenerateShareLink(form.Id, shareExpiry, allowMultipleResponses);
                if (!string.IsNullOrEmpty(token))
                {
                    shareUrl = $"{Navigation.BaseUri}share/{form.Id}?token={token}";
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
            if (form == null) return;

            try
            {
                var success = await Helper.RevokeShareLink(form.Id);
                if (success)
                {
                    shareUrl = null;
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
            showShareModal = false;
            StateHasChanged();
        }

        protected async Task ExportToCsv()
        {
            try
            {
                var csvContent = GenerateCsvContent();
                var fileName = $"{form?.Name?.Replace(" ", "_")}_responses.csv";
                await DownloadFile(csvContent, fileName, "text/csv");
            } 
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Error exporting to CSV: {ex.Message}");
            }
        }

        protected async Task ExportToExcel()
        {
            try
            {
                var htmlContent = GenerateHtmlTableContent();
                var fileName = $"{form?.Name?.Replace(" ", "_")}_responses.xlsx";
                await DownloadFile(htmlContent, fileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Error exporting to Excel: {ex.Message}");
            }
        }

        private string GenerateCsvContent()
        {
            var fields = new List<string> { "ID" };
            fields.AddRange(formFields
                .Where(f => f.Key != "FirstName" && f.Key != "LastName")
                .Select(f => f.Label));
            var displayFields = formFields.Where(f => f.Key != "FirstName" && f.Key != "LastName").ToList();

            fields.AddRange(new[] { "Submission Date", "Submitted By", "IP Address" });

            var csv = new List<string> { string.Join(",", fields.Select(EscapeCsvField)) };

            foreach (var response in responses.OrderByDescending(r => r.SubmittedAt))
            {
                var row = new List<string> { response.Id.ToString() };

                Dictionary<string, string> responseData = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(response.ResponseData))
                {
                    try
                    {
                        // First try normal deserialization
                        responseData = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.ResponseData)
               ?? new Dictionary<string, string>();
                    }
                    catch (JsonSerializationException)
                    {
                        // If it fails, try deserializing as a string first
                        try
                        {
                            var innerJson = JsonConvert.DeserializeObject<string>(response.ResponseData);
                            if (!string.IsNullOrEmpty(innerJson))
                            {
                                responseData = JsonConvert.DeserializeObject<Dictionary<string, string>>(innerJson)
                                            ?? new Dictionary<string, string>();
                            }
                        }
                        catch (Exception ex2)
                        {
                            Console.WriteLine($"Error double-deserializing response data for ID {response.Id}: {ex2.Message}");
                        }
                    }
                }

                string firstName = responseData.ContainsKey("FirstName") ? responseData["FirstName"] : "";
                string middleName = responseData.ContainsKey("MiddleName") ? responseData["MiddleName"] : "";
                string lastName = responseData.ContainsKey("LastName") ? responseData["LastName"] : "";
                string fullName = $"{firstName} {middleName} {lastName}".Trim();
                 row.Add(EscapeCsvField(fullName));
                foreach (var field in formFields.Where(f => f.Key != "FirstName" && f.Key != "LastName"))
                {
                    var value = responseData.ContainsKey(field.Key) ? responseData[field.Key] : "";
                    row.Add(EscapeCsvField(value));
                }

                row.AddRange(new[]
                {
            response.SubmittedAt.ToString("yyyy-MM-dd HH:mm:ss"),
            EscapeCsvField(response.SubmittedBy ?? "Anonymous"),
            EscapeCsvField(response.IPAddress ?? "")
        });

                csv.Add(string.Join(",", row));
            }

            return string.Join("\n", csv);
        }

        private string EscapeCsvField(string field)
        {
               if (string.IsNullOrEmpty(field)) return "\"\"";

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
        private string GenerateHtmlTableContent()
        {
            var displayFields = formFields.Where(f => f.Key != "FirstName" && f.Key != "LastName").ToList();

            var html = new System.Text.StringBuilder();

            // HTML header with CSS styling
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"en\">");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset=\"UTF-8\">");
            html.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
            html.AppendLine("    <title>Form Responses - " + EscapeHtml(form?.Name ?? "Unknown Form") + "</title>");
            html.AppendLine("    <style>");
            html.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f8f9fa; color: #333; }");
            html.AppendLine("        .container { max-width: 100%; background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }");
            html.AppendLine("        .header { text-align: center; margin-bottom: 30px; border-bottom: 2px solid #007bff; padding-bottom: 15px; }");
            html.AppendLine("        .header h1 { color: #007bff; margin: 0; font-size: 24px; }");
            html.AppendLine("        .header .subtitle { color: #666; font-size: 14px; margin-top: 5px; }");
            html.AppendLine("        .summary { background: #e9ecef; padding: 15px; border-radius: 5px; margin-bottom: 20px; }");
            html.AppendLine("        .summary p { margin: 5px 0; }");
            html.AppendLine("        table { width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 12px; }");
            html.AppendLine("        th { background-color: #007bff; color: white; padding: 12px 8px; text-align: left; font-weight: 600; border: 1px solid #ddd; }");
            html.AppendLine("        td { padding: 10px 8px; border: 1px solid #ddd; vertical-align: top; }");
            html.AppendLine("        tr:nth-child(even) { background-color: #f8f9fa; }");
            html.AppendLine("        tr:hover { background-color: #e3f2fd; }");
            html.AppendLine("        .response-id { font-weight: bold; color: #007bff; }");
            html.AppendLine("        .timestamp { color: #666; font-size: 11px; }");
            html.AppendLine("        .anonymous { color: #999; font-style: italic; }");
            html.AppendLine("        .empty-field { color: #ccc; font-style: italic; }");
            html.AppendLine("        .footer { margin-top: 30px; text-align: center; color: #666; font-size: 12px; border-top: 1px solid #ddd; padding-top: 15px; }");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("    <div class=\"container\">");
            html.AppendLine("        <div class=\"header\">");
            html.AppendLine("            <h1>" + EscapeHtml(form?.Name ?? "Unknown Form") + " - Responses</h1>");
            html.AppendLine("            <div class=\"subtitle\">Generated on " + DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt") + "</div>");
            html.AppendLine("        </div>");

            // Summary section
            html.AppendLine("        <div class=\"summary\">");
            html.AppendLine("            <p><strong>Total Responses:</strong> " + responses.Count + "</p>");
            html.AppendLine("            <p><strong>Form ID:</strong> " + (form?.Id.ToString() ?? "N/A") + "</p>");
            if (form?.CreatedDate != null)
            {
                html.AppendLine("            <p><strong>Form Created:</strong> " + form.CreatedDate.Value.ToString("MMMM dd, yyyy") + "</p>");
            }
            html.AppendLine("        </div>");

            // Table section
            html.AppendLine("        <table>");
            html.AppendLine("            <thead>");
            html.AppendLine("                <tr>");
            html.AppendLine("                    <th>ID</th>");
            html.AppendLine("                    <th>Full Name</th>");

            // Add form field headers
            foreach (var field in displayFields)
            {
                html.AppendLine("                    <th>" + EscapeHtml(field.Label) + "</th>");
            }

            html.AppendLine("                    <th>Submission Date</th>");
            html.AppendLine("                    <th>Submitted By</th>");
            html.AppendLine("                    <th>IP Address</th>");
            html.AppendLine("                </tr>");
            html.AppendLine("            </thead>");
            html.AppendLine("            <tbody>");

            // Table rows for each response
            foreach (var response in responses.OrderByDescending(r => r.SubmittedAt))
            {
                html.AppendLine("                <tr>");

                // Response ID
                html.AppendLine("                    <td class=\"response-id\">" + response.Id + "</td>");

                // Full Name
                Dictionary<string, string> responseData = GetResponseData(response);
                string firstName = responseData.ContainsKey("FirstName") ? responseData["FirstName"] : "";
                string middleName = responseData.ContainsKey("MiddleName") ? responseData["MiddleName"] : "";
                string lastName = responseData.ContainsKey("LastName") ? responseData["LastName"] : "";
                string fullName = $"{firstName} {middleName} {lastName}".Trim();
                html.AppendLine("                    <td>" + (string.IsNullOrEmpty(fullName) ? "<span class=\"empty-field\">Not provided</span>" : EscapeHtml(fullName)) + "</td>");

                // Form fields
                foreach (var field in displayFields)
                {
                    var value = responseData.ContainsKey(field.Key) ? responseData[field.Key] : "";
                    html.AppendLine("                    <td>" + (string.IsNullOrEmpty(value) ? "<span class=\"empty-field\">-</span>" : EscapeHtml(value)) + "</td>");
                }

                // Submission details
                html.AppendLine("                    <td class=\"timestamp\">" + response.SubmittedAt.ToString("MMM dd, yyyy HH:mm") + "</td>");
                html.AppendLine("                    <td>" + (string.IsNullOrEmpty(response.SubmittedBy) ? "<span class=\"anonymous\">Anonymous</span>" : EscapeHtml(response.SubmittedBy)) + "</td>");
                html.AppendLine("                    <td>" + (string.IsNullOrEmpty(response.IPAddress) ? "<span class=\"empty-field\">-</span>" : EscapeHtml(response.IPAddress)) + "</td>");

                html.AppendLine("                </tr>");
            }

            html.AppendLine("            </tbody>");
            html.AppendLine("        </table>");

            // Footer
            html.AppendLine("        <div class=\"footer\">");
            html.AppendLine("            <p>Generated by FormBuilder System</p>");
            html.AppendLine("        </div>");
            html.AppendLine("    </div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return html.ToString();
        }

        private string EscapeHtml(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return System.Net.WebUtility.HtmlEncode(text);
        }


        private async Task DownloadFile(string content, string fileName, string contentType)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            await JSRuntime.InvokeVoidAsync("downloadFile", bytes, fileName, contentType);
        }

    }

    public class FormField
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string FieldType { get; set; } = "text"; // text, checkbox, etc.
        public List<string> Options { get; set; } = new List<string>();
    }
}