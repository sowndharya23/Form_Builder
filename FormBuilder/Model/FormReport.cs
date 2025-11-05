namespace FormBuilder.Model
{
    public class FormReport
    {
        public int Id { get; set; }
        public int FormTemplateId { get; set; }
        public string ReportName { get; set; }
        public string ReportConfig { get; set; }
        public DateTime CreatedDate { get; set; }
        public FormTemplate FormTemplate  { get; set;}
    }
}
