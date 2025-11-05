using FormBuilder.Base;
using FormBuilder.Model;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace FormBuilder
{
    public static class Helper
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly string baseUrl = "https://highqcare.com/formapi/api";
        //private static readonly string baseUrl = "https://localhost:7105/api";      
        static Helper()
        {
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", "FormBuilder");
        }

        #region Form Methods
        public static async Task<List<FormTemplate>> GetFormAsync()
        {
            try
            {
                string url = $"{baseUrl}/GetForm";
                var response = await _httpClient.GetAsync($"{baseUrl}/GetForm");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                var forms = JsonConvert.DeserializeObject<List<FormTemplate>>(result);
                return forms ?? new List<FormTemplate>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP request error: {ex.Message}");
                return new List<FormTemplate>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON parsing error: {ex.Message}");
                return new List<FormTemplate>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return new List<FormTemplate>();
            }
        }
        //public static async Task<FormDesignerBase> PostFormbytemplateAsync(FormTemplate formData)
        //{
        //    try
        //    {
        //        var formToSend = new FormTemplate
        //        {
        //            Name = formData.Name,
        //            FormData = formData.FormData,
        //            CreatedDate = DateTime.UtcNow,
        //            UpdatedDate = DateTime.UtcNow,
        //            Description = formData.Description,
        //            Version = formData.Version,
        //            ShareToken = Guid.NewGuid().ToString(),
        //            ShareExpiry = DateTime.UtcNow.AddDays(30),
        //            AllowMultipleResponses = true
        //        };

        //        string jsonData = JsonConvert.SerializeObject(formToSend);
        //        var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //        var response = await _httpClient.PostAsync($"{baseUrl}/PostForm", content);
        //        var responseContent = await response.Content.ReadAsStringAsync();

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            return ErrorResult(
        //                $"Error {response.StatusCode}: {response.ReasonPhrase}. " +
        //                $"Details: {responseContent}"
        //            );
        //        }

        //        var createdForm = JsonConvert.DeserializeObject<FormTemplate>(responseContent);
        //        return new FormDesignerBase
        //        {
        //            _statusMessage = "Form successfully submitted.",
        //            CreatedFormId = createdForm?.Id
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return ErrorResult($"Unexpected error: {ex.Message}");
        //    }
        //}
        public static async Task<FormDesignerBase> PostFormAsync(FormTemplate formData)
        {
            try
            {
                string ControlJson = JsonConvert.SerializeObject(formData.Controls,
                    new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    });
                var formToSend = new
                {
                    Id = 0,
                    Name = formData.Name ?? "Untitled Form",
                    Description = formData.Description ?? string.Empty,
                    FormData = ControlJson,
                    Controls = formData.Controls?.Cast<object>().ToList() ?? new List<object>(),
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IsPublished = false,
                    SubmissionCount = 0,
                    Version = 1,
                    Versions = new List<object>(),
                    IsLatestVersion = true,
                    BaseVersionId = (int?)null,
                    CreatedBy = "System",
                    IsPublic = false,
                    ShareToken = Guid.NewGuid().ToString(),
                    ShareExpiry = DateTime.UtcNow.AddDays(30),
                    AllowMultipleResponses = true
                };
                string jsonData = JsonConvert.SerializeObject(formToSend);

                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{baseUrl}/PostForm", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"API Response: {response.StatusCode} - {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    return ErrorResult($"Error {response.StatusCode}: {response.ReasonPhrase}. Details: {responseContent}");
                }

                var createdForm = JsonConvert.DeserializeObject<FormTemplate>(responseContent);

                return new FormDesignerBase
                {
                    _statusMessage = "Form successfully submitted.",
                    CreatedFormId = createdForm?.Id
                };
            }
            catch (Exception ex)
            {
                return ErrorResult($"Unexpected error: {ex.Message}");
            }
        }


        public static FormDesignerBase ErrorResult(string message) =>
            new FormDesignerBase
            {
                Forms = new List<FormTemplate>(),
                _statusMessage = message
            };

        public static async Task<FormTemplate?> GetFormById(int? id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}/GetForm/{id}");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                var form = JsonConvert.DeserializeObject<FormTemplate>(result);
                return form;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
                return null;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Deserialization Error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return null;
            }
        }
        public static async Task<bool> PutAsJsonAsync(int? id, FormTemplate formData)
        {
            try
            {
                string ControlJson = JsonConvert.SerializeObject(formData.Controls,
                    new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    });

                var formToSend = new
                {
                    Id = id,
                    Name = formData.Name ?? "Untitled Form",
                    Description = formData.Description ?? string.Empty,
                    FormData = ControlJson,
                    Controls = formData.Controls?.Cast<object>().ToList() ?? new List<object>(),
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IsPublished = false,
                    SubmissionCount = 0,
                    Version = 1,
                    Versions = new List<object>(),
                    IsLatestVersion = true,
                    BaseVersionId = (int?)null,
                    CreatedBy = "System",
                    IsPublic = false,
                    ShareToken = Guid.NewGuid().ToString(),
                    ShareExpiry = DateTime.UtcNow.AddDays(30),
                    AllowMultipleResponses = true
                };
                var response = await _httpClient.PutAsJsonAsync($"{baseUrl}/PutForm/{id}", formToSend);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Form updated successfully!");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error: {response.StatusCode} - {errorContent}");
                    return false;
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request exception: {e.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return false;
            }
        }
       
        public static async Task<bool> DeleteFormAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{baseUrl}/DeleteForm/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Template Methods
        public static async Task<Template> GetTemplateJson(int? id)
        {
            try
            {
                string url = $"{baseUrl}/GetTemplate/{id}";
                var response = await _httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                var template = JsonConvert.DeserializeObject<Template>(result);
                return template;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
                return null;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Deserialization Error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return null;
            }
        }
        public static async Task<bool> SaveTemplateAsync(Template template)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(template);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/PostTemplate", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    return result?.success == true || response.StatusCode == System.Net.HttpStatusCode.OK;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving template: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> UpdateTemplateAsync(Template template)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(template);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{baseUrl}/PutTemplate/{template.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating template: {ex.Message}");
                return false;
            }
        }
        public static async Task<List<Template>> GetAllTemplatesAsync()
        {
            try
            {
                string url = $"{baseUrl}/GetTemplates";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                var templates = JsonConvert.DeserializeObject<List<Template>>(result);
                return templates ?? new List<Template>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all templates: {ex.Message}");
                return new List<Template>();
            }
        }
        public static async Task<bool> DeleteTemplateAsync(int id)
        {
            try
            {
                string url = $"{baseUrl}/DeleteTemplate/{id}";
                var response = await _httpClient.DeleteAsync($"{baseUrl}/DeleteTemplate/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        #endregion
       
        #region Form Responses Methods

        public static async Task<bool> SaveFormResponse(int formId, string responseData, string submittedBy = null, string ipAddress = null)
        {
            try
            {
                var formResponse = new FormResponse
                {
                    FormTemplateId = formId,
                    ResponseData = responseData,
                    SubmittedAt = DateTime.UtcNow,
                    SubmittedBy = submittedBy ?? "Anonymous",
                    IPAddress = ipAddress ?? "0.0.0.0"
                };

                string jsonData = JsonConvert.SerializeObject(formResponse);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/PostFormResponse", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving form response: {ex.Message}");
                return false;
            }
        }

        public static async Task<List<FormResponse>> GetFormResponses(int formId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}/GetFormResponses/{formId}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                var responses = JsonConvert.DeserializeObject<List<FormResponse>>(result);
                return responses ?? new List<FormResponse>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP request error: {ex.Message}");
                return new List<FormResponse>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON parsing error: {ex.Message}");
                return new List<FormResponse>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return new List<FormResponse>();
            }
        }

        public static async Task<FormResponse> GetFormResponseById(int responseId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}/GetFormResponse/{responseId}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<FormResponse>(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting form response: {ex.Message}");
                return null;
            }
        }

        public static async Task<bool> DeleteFormResponse(int responseId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{baseUrl}/DeleteFormResponse/{responseId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting form response: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Report Methods

        public static async Task<FormReport> CreateReport(int formId, string reportName, string reportConfig)
        {
            try
            {
                var report = new FormReport
                {
                    FormTemplateId = formId,
                    ReportName = reportName,
                    ReportConfig = reportConfig,
                    CreatedDate = DateTime.UtcNow
                };

                string jsonData = JsonConvert.SerializeObject(report);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/PostReport", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<FormReport>(result);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating report: {ex.Message}");
                return null;
            }
        }

        public static async Task<List<FormReport>> GetFormReports(int formId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}/GetReports/{formId}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                var reports = JsonConvert.DeserializeObject<List<FormReport>>(result);
                return reports ?? new List<FormReport>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting form reports: {ex.Message}");
                return new List<FormReport>();
            }
        }

        public static async Task<FormReport> GetReportById(int reportId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}/GetReport/{reportId}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<FormReport>(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting report: {ex.Message}");
                return null;
            }
        }

        public static async Task<bool> UpdateReport(int reportId, string reportName, string reportConfig)
        {
            try
            {
                var report = new
                {
                    ReportName = reportName,
                    ReportConfig = reportConfig,
                    UpdatedDate = DateTime.UtcNow
                };

                string jsonData = JsonConvert.SerializeObject(report);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{baseUrl}/PutReport/{reportId}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating report: {ex.Message}");
                return false;
            }
        }

        public static async Task<bool> DeleteReport(int reportId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{baseUrl}/DeleteReport/{reportId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting report: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Share Methods
        public static async Task<string> GenerateShareLink(int formid, DateTime? expiry = null, bool allowMultiple = true)
        {
            var form = await GetFormById(formid);
            if (form == null)
            {
                return null;
            }
            var token = Guid.NewGuid().ToString();
            form.ShareToken = token;
            form.IsPublic = true;
            form.ShareExpiry = expiry;
            form.AllowMultipleResponses = allowMultiple;
            await PutAsJsonFormAsync(formid, form);
            return token;
        }

        public static async Task<bool> RevokeShareLink(int formid)
        {
            var form = await GetFormById(formid);
            if (form == null) return false;
            var token = Guid.NewGuid().ToString();
            form.IsPublic = false;
            form.ShareToken = token;
            form.ShareExpiry = null;

            await PutAsJsonFormAsync(formid, form);
            return true;
        }
        public static async Task<bool> PutAsJsonFormAsync(int? id, FormTemplate formData)
        {
            try
            {

                var formToSend = new
                {
                    Id = id,
                    Name = formData.Name ?? "Untitled Form",
                    Description = formData.Description ?? string.Empty,
                    FormData = formData.FormData,
                    Controls = formData.Controls?.Cast<object>().ToList() ?? new List<object>(),
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IsPublished = false,
                    SubmissionCount = 0,
                    Version = 1,
                    Versions = new List<object>(),
                    IsLatestVersion = true,
                    BaseVersionId = (int?)null,
                    CreatedBy = "System",
                    IsPublic = false,
                    ShareToken = formData.ShareToken,
                    ShareExpiry = DateTime.UtcNow.AddDays(30),
                    AllowMultipleResponses = true
                };
                var response = await _httpClient.PutAsJsonAsync($"{baseUrl}/PutForm/{id}", formToSend);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Form updated successfully!");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error: {response.StatusCode} - {errorContent}");
                    return false;
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request exception: {e.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return false;
            }
        }
        public static async Task<FormTemplate> GetFormByToken(string token)
        {
            try
            {
                string url = $"{baseUrl}/GetFormByToken/{token}";
                var response = await _httpClient.GetAsync($"{baseUrl}/GetFormByToken/{token}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                var form = JsonConvert.DeserializeObject<FormTemplate>(result);
                if (form?.ShareExpiry != null && form.ShareExpiry < DateTime.UtcNow)
                {
                    await RevokeShareLink(form.Id);
                    return null;
                }

                return form;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting form by token: {ex.Message}");
                return null;
            }
        }

        #endregion
    }
}
