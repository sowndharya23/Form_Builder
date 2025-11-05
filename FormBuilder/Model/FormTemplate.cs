using FormBuilder.Base;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using static FormBuilder.Pages.Dashboard;

namespace FormBuilder.Model
{
    public class FormTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Untitled Form";
        public string FormData { get; set; }
        public string Description { get; set; }
        public List<FormControlBase> Controls { get; set; } = new List<FormControlBase>();
        public bool IsPublished { get; set; }
        public int SubmissionCount { get; set; }
        //Versioning properties
        public int Version { get; set; } = 1;
        public List<FormVersion> Versions { get; set; } = new List<FormVersion>();
        public bool IsLatestVersion { get; set; } = true;
        public int? BaseVersionId { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "System";
        // New properties for sharing
        public bool IsPublic { get; set; }
        public string ShareToken { get; set; }
        public DateTime? ShareExpiry { get; set; }
        public bool AllowMultipleResponses { get; set; }

        // Navigation properties
        //public List<FormResponse> Responses { get; set; } = new();
        //public List<FormReport> Reports { get; set; } = new();
    }
    
}
