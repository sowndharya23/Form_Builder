namespace FormBuilder.Model
{
    public class FormResponse
    {
        public int Id { get; set; }
        public int FormTemplateId { get; set; }
        public string ResponseData { get; set; } 
        // JSON string of form responses
        public DateTime SubmittedAt { get; set; }
        public string SubmittedBy { get; set; } 
        public string IPAddress { get; set; }

        // Navigation property
        public FormTemplate FormTemplate { get; set; }
    }
}
